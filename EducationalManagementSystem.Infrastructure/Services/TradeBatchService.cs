using DocumentFormat.OpenXml.Drawing;
using EducationalManagementSystem.Application.IRepositories;
using EducationalManagementSystem.Application.Services;
using EducationalManagementSystem.Domain.Entities;
using EducationalManagementSystem.Shared.Constants;
using EducationalManagementSystem.Shared.DTOs.TradeBatch;
using EducationalManagementSystem.Shared.Models;
using System.Net;

namespace EducationalManagementSystem.Infrastructure.Services
{
    public class TradeBatchService : ITradeBatchService
    {
        private readonly ITradeBatchRepository _batchRepository;
        private readonly IExaminationBoardTradeRepository _boardTradeRepository;

        public TradeBatchService(ITradeBatchRepository batchRepository, IExaminationBoardTradeRepository boardTradeRepository)
        {
            _batchRepository = batchRepository;
            _boardTradeRepository = boardTradeRepository;
        }

        public async Task<ApiResponse<TradeBatchDto>> CreateBatchAsync(CreateTradeBatchDto request)
        {
            if (!await _batchRepository.IsBatchNumberUniqueAsync(request.BatchNumber))
            {
                return new ApiResponse<TradeBatchDto> { Success = false, Message = "A batch with this number already exists.", StatusCode = (int)HttpStatusCode.BadRequest };
            }

            var boardTrade = await _boardTradeRepository.GetByIdAsync(request.ExaminationBoardTradeId);
            if (boardTrade == null)
                return new ApiResponse<TradeBatchDto> { Success = false, Message = "The specified Trade and Board combination does not exist.", StatusCode = (int)HttpStatusCode.NotFound };

            var batch = new TradeBatch
            {
                ExaminationBoardTradeId = request.ExaminationBoardTradeId,
                BatchNumber = request.BatchNumber,
                Session = request.Session,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                StartTime = TimeOnly.Parse(request.StartTime),
                EndTime = TimeOnly.Parse(request.EndTime),
                MaxStudents = request.MaxStudents,
                Status = request.Status
            };

            await _batchRepository.AddAsync(batch);
            var newBatch = await _batchRepository.GetBatchByIdWithDetailsAsync(batch.Id);
            return new ApiResponse<TradeBatchDto> { Success = true, Data = MapBatchToDto(newBatch!), Message = SuccessMessages.CREATED_SUCCESS, StatusCode = (int)HttpStatusCode.Created };
        }

        public async Task<ApiResponse<List<TradeBatchDto>>> GetAllBatchesAsync(PaginationFilter filter)
        {
            var result = await _batchRepository.GetAllBatchesWithDetailsAsync(filter);

            var batchDtos = result.Data.Select(MapBatchToDto).ToList();

            var paginationInfo = new PaginationInfo
            {
                TotalRecords = result.TotalRecords,
                PageNumber = filter.PageNumber,
                PageSize = filter.PageSize,
                TotalPages = (int)Math.Ceiling(result.TotalRecords / (double)filter.PageSize),
                HasPreviousPage = filter.PageNumber > 1,
                HasNextPage = filter.PageNumber < (int)Math.Ceiling(result.TotalRecords / (double)filter.PageSize)
            };

            return new ApiResponse<List<TradeBatchDto>> { Success = true, Data = batchDtos, Pagination = paginationInfo, StatusCode = (int)HttpStatusCode.OK };
        }

        public async Task<ApiResponse<TradeBatchDto>> GetBatchByIdAsync(int id)
        {
            var batch = await _batchRepository.GetBatchByIdWithDetailsAsync(id);
            if (batch == null)
                return new ApiResponse<TradeBatchDto> { Success = false, Message = ErrorMessages.BATCH_NOT_FOUND, StatusCode = (int)HttpStatusCode.NotFound };
            return new ApiResponse<TradeBatchDto> { Success = true, Data = MapBatchToDto(batch), StatusCode = (int)HttpStatusCode.OK };
        }

        public async Task<ApiResponse<TradeBatchDto>> UpdateBatchAsync(int id, UpdateTradeBatchDto request)
        {
            if (!await _batchRepository.IsBatchNumberUniqueAsync(request.BatchNumber, id))
            {
                return new ApiResponse<TradeBatchDto> { Success = false, Message = "A batch with this number already exists.", StatusCode = (int)HttpStatusCode.BadRequest };
            }

            var batch = await _batchRepository.GetByIdAsync(id);
            if (batch == null)
                return new ApiResponse<TradeBatchDto> { Success = false, Message = ErrorMessages.BATCH_NOT_FOUND, StatusCode = (int)HttpStatusCode.NotFound };

            batch.BatchNumber = request.BatchNumber;
            batch.Session = request.Session;
            batch.StartDate = request.StartDate;
            batch.EndDate = request.EndDate;
            batch.StartTime = TimeOnly.Parse(request.StartTime);
            batch.EndTime = TimeOnly.Parse(request.EndTime);
            batch.MaxStudents = request.MaxStudents;
            batch.Status = request.Status;

            await _batchRepository.UpdateAsync(batch);
            var updatedBatch = await _batchRepository.GetBatchByIdWithDetailsAsync(id);
            return new ApiResponse<TradeBatchDto> { Success = true, Data = MapBatchToDto(updatedBatch!), Message = SuccessMessages.UPDATED_SUCCESS, StatusCode = (int)HttpStatusCode.OK };
        }

        public async Task<ApiResponse> DeleteBatchAsync(int id)
        {
            var batch = await _batchRepository.GetByIdAsync(id);
            if (batch == null)
                return new ApiResponse { Success = false, Message = ErrorMessages.BATCH_NOT_FOUND, StatusCode = (int)HttpStatusCode.NotFound };

            if (batch.CurrentStudents > 0)
                return new ApiResponse { Success = false, Message = "Cannot delete a batch with enrolled students.", StatusCode = (int)HttpStatusCode.BadRequest };

            await _batchRepository.DeleteAsync(batch);
            return new ApiResponse { Success = true, Message = SuccessMessages.DELETED_SUCCESS, StatusCode = (int)HttpStatusCode.OK };
        }

        private TradeBatchDto MapBatchToDto(TradeBatch batch)
        {
            return new TradeBatchDto
            {
                Id = batch.Id,
                BatchNumber = batch.BatchNumber,
                Session = batch.Session,
                StartDate = batch.StartDate,
                EndDate = batch.EndDate,
                StartTime = batch.StartTime?.ToString("HH:mm"),
                EndTime = batch.EndTime?.ToString("HH:mm"),
                MaxStudents = batch.MaxStudents,
                CurrentStudents = batch.CurrentStudents,
                Status = batch.Status,
                ExaminationBoardTradeId = batch.ExaminationBoardTradeId,
                TradeName = batch.ExaminationBoardTrade.Trade.Name,
                BoardName = batch.ExaminationBoardTrade.ExaminationBoard.Name,
                DurationInMonths = batch.ExaminationBoardTrade.DurationInMonths
            };
        }
    }
}
