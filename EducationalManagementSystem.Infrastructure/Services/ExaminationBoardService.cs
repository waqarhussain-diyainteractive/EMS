using EducationalManagementSystem.Application.IRepositories;
using EducationalManagementSystem.Application.Services;
using EducationalManagementSystem.Domain.Entities;
using EducationalManagementSystem.Shared.Constants;
using EducationalManagementSystem.Shared.DTOs.ExaminationBoard;
using EducationalManagementSystem.Shared.Models;
using System.Net;
using System.Linq.Dynamic.Core;

namespace EducationalManagementSystem.Infrastructure.Services
{
    public class ExaminationBoardService : IExaminationBoardService
    {
        private readonly IExaminationBoardRepository _boardRepository;
        private readonly IExaminationBoardTradeRepository _boardTradeRepository;
        private readonly ITradeRepository _tradeRepository;

        public ExaminationBoardService(
            IExaminationBoardRepository boardRepository,
            IExaminationBoardTradeRepository boardTradeRepository,
            ITradeRepository tradeRepository)
        {
            _boardRepository = boardRepository;
            _boardTradeRepository = boardTradeRepository;
            _tradeRepository = tradeRepository;
        }

        public async Task<ApiResponse<BoardDto>> CreateBoardAsync(CreateBoardDto request)
        {
            if (!await _boardRepository.IsNameUniqueAsync(request.Name))
                return new ApiResponse<BoardDto> { Success = false, Message = "An examination board with this name already exists.", StatusCode = (int)HttpStatusCode.BadRequest };

            var board = new ExaminationBoard
            {
                Name = request.Name,
                Description = request.Description,
                ContactEmail = request.ContactEmail,
                ContactPhone = request.ContactPhone,
                Address = request.Address,
                IsActive = true
            };

            var createdBoard = await _boardRepository.AddAsync(board);
            return new ApiResponse<BoardDto> { Success = true, Data = MapBoardToDto(createdBoard), Message = SuccessMessages.CREATED_SUCCESS, StatusCode = (int)HttpStatusCode.Created };
        }

        public async Task<ApiResponse<List<BoardDto>>> GetAllBoardsAsync(PaginationFilter filter)
        {
            // 1. Call the new repository method that handles DB-level filtering
            var paginatedResult = await _boardRepository.GetPaginatedBoardsAsync(filter);

            // 2. Map the resulting page of data to DTOs
            var boardDtos = paginatedResult.Data.Select(MapBoardToDto).ToList();

            // 3. Create the pagination metadata object
            var totalPages = (int)Math.Ceiling(paginatedResult.TotalRecords / (double)filter.PageSize);
            var paginationInfo = new PaginationInfo
            {
                TotalRecords = paginatedResult.TotalRecords,
                PageNumber = filter.PageNumber,
                PageSize = filter.PageSize,
                TotalPages = totalPages,
                HasPreviousPage = filter.PageNumber > 1,
                HasNextPage = filter.PageNumber < totalPages
            };

            // 4. Construct and return the final API response
            return new ApiResponse<List<BoardDto>>
            {
                Success = true,
                Data = boardDtos,
                Pagination = paginationInfo,
                StatusCode = (int)HttpStatusCode.OK
            };
        }

        public async Task<ApiResponse<BoardDto>> GetBoardByIdAsync(int id)
        {
            var board = await _boardRepository.GetByIdAsync(id);
            if (board == null)
                return new ApiResponse<BoardDto> { Success = false, Message = "Examination Board not found.", StatusCode = (int)HttpStatusCode.NotFound };

            return new ApiResponse<BoardDto> { Success = true, Data = MapBoardToDto(board), StatusCode = (int)HttpStatusCode.OK };
        }

        public async Task<ApiResponse<BoardDto>> UpdateBoardAsync(int id, UpdateBoardDto request)
        {
            var board = await _boardRepository.GetByIdAsync(id);
            if (board == null)
                return new ApiResponse<BoardDto> { Success = false, Message = "Examination Board not found.", StatusCode = (int)HttpStatusCode.NotFound };

            if (board.Name != request.Name && !await _boardRepository.IsNameUniqueAsync(request.Name, id))
                return new ApiResponse<BoardDto> { Success = false, Message = "An examination board with this name already exists.", StatusCode = (int)HttpStatusCode.BadRequest };

            board.Name = request.Name;
            board.Description = request.Description;
            board.ContactEmail = request.ContactEmail;
            board.ContactPhone = request.ContactPhone;
            board.Address = request.Address;
            board.IsActive = request.IsActive;

            await _boardRepository.UpdateAsync(board);
            return new ApiResponse<BoardDto> { Success = true, Data = MapBoardToDto(board), Message = SuccessMessages.UPDATED_SUCCESS, StatusCode = (int)HttpStatusCode.OK };
        }

        public async Task<ApiResponse> DeleteBoardAsync(int id)
        {
            var board = await _boardRepository.GetByIdAsync(id);
            if (board == null)
                return new ApiResponse { Success = false, Message = "Examination Board not found.", StatusCode = (int)HttpStatusCode.NotFound };

            await _boardRepository.DeleteAsync(board);
            return new ApiResponse { Success = true, Message = SuccessMessages.DELETED_SUCCESS, StatusCode = (int)HttpStatusCode.OK };
        }

        public async Task<ApiResponse<ExaminationBoardTradeDto>> AssignTradeToBoardAsync(int boardId, AssignTradeToBoardDto request)
        {
            var board = await _boardRepository.GetByIdAsync(boardId);
            if (board == null)
                return new ApiResponse<ExaminationBoardTradeDto> { Success = false, Message = "Examination Board not found.", StatusCode = (int)HttpStatusCode.NotFound };

            var trade = await _tradeRepository.GetByIdAsync(request.TradeId);
            if (trade == null)
                return new ApiResponse<ExaminationBoardTradeDto> { Success = false, Message = ErrorMessages.TRADE_NOT_FOUND, StatusCode = (int)HttpStatusCode.NotFound };

            var existingLink = await _boardTradeRepository.FindAsync(bt => bt.ExaminationBoardId == boardId && bt.TradeId == request.TradeId);
            if (existingLink.Any())
                return new ApiResponse<ExaminationBoardTradeDto> { Success = false, Message = "This trade is already assigned to this board.", StatusCode = (int)HttpStatusCode.BadRequest };

            var boardTrade = new ExaminationBoardTrade
            {
                ExaminationBoardId = boardId,
                TradeId = request.TradeId,
                DurationInMonths = request.DurationInMonths,
                Fee = request.Fee,
                IsFree = request.IsFree
            };

            var createdLink = await _boardTradeRepository.AddAsync(boardTrade);

            // Before returning, map the created entity to our safe DTO.
            var responseDto = new ExaminationBoardTradeDto
            {
                Id = createdLink.Id,
                ExaminationBoardId = createdLink.ExaminationBoardId,
                TradeId = createdLink.TradeId,
                DurationInMonths = createdLink.DurationInMonths,
                Fee = createdLink.Fee,
                IsFree = createdLink.IsFree,
                IsActive = createdLink.IsActive
            };

            return new ApiResponse<ExaminationBoardTradeDto> { Success = true, Data = responseDto, Message = "Trade assigned to board successfully.", StatusCode = (int)HttpStatusCode.Created };
        }

        public async Task<ApiResponse<List<BoardTradeListDto>>> GetBoardTradeListAsync()
        {
            var boardTrades = await _boardTradeRepository.GetAllWithDetailsAsync();

            var dtoList = boardTrades.Select(bt => new BoardTradeListDto
            {
                Id = bt.Id,
                DisplayName = $"{bt.Trade.Name} ({bt.ExaminationBoard.Name})"
            }).ToList();

            return new ApiResponse<List<BoardTradeListDto>> { Success = true, Data = dtoList, StatusCode = (int)HttpStatusCode.OK };
        }

        private BoardDto MapBoardToDto(ExaminationBoard board) => new BoardDto
        {
            Id = board.Id,
            Name = board.Name,
            Description = board.Description,
            ContactEmail = board.ContactEmail,
            ContactPhone = board.ContactPhone,
            Address = board.Address,
            IsActive = board.IsActive
        };
    }
}
