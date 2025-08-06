using EducationalManagementSystem.Application.IRepositories;
using EducationalManagementSystem.Application.Services;
using EducationalManagementSystem.Domain.Entities;
using EducationalManagementSystem.Shared.Constants;
using EducationalManagementSystem.Shared.DTOs.Consumable;
using EducationalManagementSystem.Shared.DTOs.Trade;
using EducationalManagementSystem.Shared.Models;
using System.Net;

namespace EducationalManagementSystem.Infrastructure.Services
{
    public class TradeService : ITradeService
    {
        private readonly ITradeRepository _tradeRepository;
        private readonly ITradeConsumableRepository _tradeConsumableRepository;
        private readonly IConsumableRepository _consumableRepository;

        public TradeService(
            ITradeRepository tradeRepository,
            ITradeConsumableRepository tradeConsumableRepository,
            IConsumableRepository consumableRepository)
        {
            _tradeRepository = tradeRepository;
            _tradeConsumableRepository = tradeConsumableRepository;
            _consumableRepository = consumableRepository;
        }

        public async Task<ApiResponse<TradeDto>> CreateTradeAsync(CreateTradeDto request)
        {
            if (!await _tradeRepository.IsNameUniqueAsync(request.Name))
                return new ApiResponse<TradeDto> { Success = false, Message = "A trade with this name already exists.", StatusCode = (int)HttpStatusCode.BadRequest };

            var trade = new Trade
            {
                Name = request.Name,
                Description = request.Description,
                IsActive = true
            };

            var createdTrade = await _tradeRepository.AddAsync(trade);
            return new ApiResponse<TradeDto> { Success = true, Data = MapTradeToDto(createdTrade), Message = SuccessMessages.CREATED_SUCCESS, StatusCode = (int)HttpStatusCode.Created };
        }

        public async Task<ApiResponse<List<TradeDto>>> GetAllTradesAsync(PaginationFilter filter)
        {
            var result = await _tradeRepository.GetPaginatedTradesAsync(filter);
            var tradeDtos = result.Data.Select(MapTradeToDto).ToList();
            var paginationInfo = new PaginationInfo
            {
                TotalRecords = result.TotalRecords,
                PageNumber = filter.PageNumber,
                PageSize = filter.PageSize,
                TotalPages = (int)Math.Ceiling(result.TotalRecords / (double)filter.PageSize),
                HasPreviousPage = filter.PageNumber > 1,
                HasNextPage = filter.PageNumber < (int)Math.Ceiling(result.TotalRecords / (double)filter.PageSize)
            };
            return new ApiResponse<List<TradeDto>> { Success = true, Data = tradeDtos, Pagination = paginationInfo, StatusCode = (int)HttpStatusCode.OK };
        }

        public async Task<ApiResponse<TradeDto>> GetTradeByIdAsync(int id)
        {
            var trade = await _tradeRepository.GetByIdAsync(id);
            if (trade == null)
                return new ApiResponse<TradeDto> { Success = false, Message = ErrorMessages.TRADE_NOT_FOUND, StatusCode = (int)HttpStatusCode.NotFound };
            return new ApiResponse<TradeDto> { Success = true, Data = MapTradeToDto(trade), StatusCode = (int)HttpStatusCode.OK };
        }

        public async Task<ApiResponse<TradeDto>> UpdateTradeAsync(int id, UpdateTradeDto request)
        {
            var trade = await _tradeRepository.GetByIdAsync(id);
            if (trade == null)
                return new ApiResponse<TradeDto> { Success = false, Message = ErrorMessages.TRADE_NOT_FOUND, StatusCode = (int)HttpStatusCode.NotFound };

            if (trade.Name != request.Name && !await _tradeRepository.IsNameUniqueAsync(request.Name, id))
                return new ApiResponse<TradeDto> { Success = false, Message = "A trade with this name already exists.", StatusCode = (int)HttpStatusCode.BadRequest };

            trade.Name = request.Name;
            trade.Description = request.Description;
            trade.IsActive = request.IsActive;

            await _tradeRepository.UpdateAsync(trade);
            return new ApiResponse<TradeDto> { Success = true, Data = MapTradeToDto(trade), Message = SuccessMessages.UPDATED_SUCCESS, StatusCode = (int)HttpStatusCode.OK };
        }

        public async Task<ApiResponse> DeleteTradeAsync(int id)
        {
            var trade = await _tradeRepository.GetByIdAsync(id);
            if (trade == null)
                return new ApiResponse { Success = false, Message = ErrorMessages.TRADE_NOT_FOUND, StatusCode = (int)HttpStatusCode.NotFound };

            await _tradeRepository.DeleteAsync(trade);
            return new ApiResponse { Success = true, Message = SuccessMessages.DELETED_SUCCESS, StatusCode = (int)HttpStatusCode.OK };
        }

        public async Task<ApiResponse<TradeConsumable>> AssignConsumableToTradeAsync(int tradeId, AssignConsumableToTradeDto request)
        {
            // --- FIX: Add full validation logic ---
            var trade = await _tradeRepository.GetByIdAsync(tradeId);
            if (trade == null)
                return new ApiResponse<TradeConsumable> { Success = false, Message = ErrorMessages.TRADE_NOT_FOUND, StatusCode = (int)HttpStatusCode.NotFound };

            var consumable = await _consumableRepository.GetByIdAsync(request.ConsumableId);
            if (consumable == null)
                return new ApiResponse<TradeConsumable> { Success = false, Message = "Consumable not found.", StatusCode = (int)HttpStatusCode.NotFound };

            var existingLink = (await _tradeConsumableRepository.FindAsync(tc => tc.TradeId == tradeId && tc.ConsumableId == request.ConsumableId)).FirstOrDefault();
            if (existingLink != null)
                return new ApiResponse<TradeConsumable> { Success = false, Message = "This consumable is already assigned to this trade.", StatusCode = (int)HttpStatusCode.BadRequest };
            // --- END OF FIX ---

            var tradeConsumable = new TradeConsumable
            {
                TradeId = tradeId,
                ConsumableId = request.ConsumableId,
                RequiredQuantity = request.RequiredQuantity,
                IsActive = true
            };

            var created = await _tradeConsumableRepository.AddAsync(tradeConsumable);
            return new ApiResponse<TradeConsumable> { Success = true, Data = created, Message = "Consumable assigned to trade successfully.", StatusCode = (int)HttpStatusCode.Created };
        }


        private TradeDto MapTradeToDto(Trade trade) => new TradeDto
        {
            Id = trade.Id,
            Name = trade.Name,
            Description = trade.Description,
            IsActive = trade.IsActive
        };
    }
}
