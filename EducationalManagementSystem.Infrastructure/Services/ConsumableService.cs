using ClosedXML.Excel;
using EducationalManagementSystem.Application.IRepositories;
using EducationalManagementSystem.Application.Services;
using EducationalManagementSystem.Domain.Entities;
using EducationalManagementSystem.Domain.Enums;
using EducationalManagementSystem.Infrastructure.Data;
using EducationalManagementSystem.Shared.Constants;
using EducationalManagementSystem.Shared.DTOs.Common;
using EducationalManagementSystem.Shared.DTOs.Consumable;
using EducationalManagementSystem.Shared.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace EducationalManagementSystem.Infrastructure.Services
{
    public class ConsumableService : IConsumableService
    {
        private readonly IConsumableRepository _consumableRepository;
        private readonly ApplicationDbContext _context; // For bulk upload transaction

        public ConsumableService(IConsumableRepository consumableRepository, ApplicationDbContext context)
        {
            _consumableRepository = consumableRepository;
            _context = context;
        }

        public async Task<ApiResponse<ConsumableDto>> CreateConsumableAsync(CreateConsumableDto request)
        {
            // Optional: Add a check for unique consumable names
            var existing = await _context.Consumables.FirstOrDefaultAsync(c => c.Name == request.Name);
            if (existing != null)
            {
                return new ApiResponse<ConsumableDto> { Success = false, Message = "A consumable with this name already exists.", StatusCode = (int)HttpStatusCode.BadRequest };
            }

            var consumable = new Consumable
            {
                Name = request.Name,
                Description = request.Description,
                Unit = request.Unit,
                UnitPrice = request.UnitPrice,
                StockQuantity = request.StockQuantity,
                MinimumStockLevel = request.MinimumStockLevel,
                Source = request.Source,
                IsActive = true
            };
            var created = await _consumableRepository.AddAsync(consumable);
            return new ApiResponse<ConsumableDto> { Success = true, Data = MapToDto(created), Message = SuccessMessages.CREATED_SUCCESS, StatusCode = (int)HttpStatusCode.Created };
        }

        public async Task<ApiResponse<List<ConsumableDto>>> GetAllConsumablesAsync(PaginationFilter filter)
        {
            // This can be enhanced with full pagination and searching
            var consumables = await _consumableRepository.GetAllAsync();
            var consumableDtos = consumables.Select(MapToDto).ToList();
            return new ApiResponse<List<ConsumableDto>> { Success = true, Data = consumableDtos, StatusCode = (int)HttpStatusCode.OK };
        }

        public async Task<ApiResponse<ConsumableDto>> GetConsumableByIdAsync(int id)
        {
            var consumable = await _consumableRepository.GetByIdAsync(id);
            if (consumable == null)
                return new ApiResponse<ConsumableDto> { Success = false, Message = "Consumable not found.", StatusCode = (int)HttpStatusCode.NotFound };

            return new ApiResponse<ConsumableDto> { Success = true, Data = MapToDto(consumable), StatusCode = (int)HttpStatusCode.OK };
        }

        public async Task<ApiResponse<ConsumableDto>> UpdateConsumableAsync(int id, UpdateConsumableDto request)
        {
            var consumable = await _consumableRepository.GetByIdAsync(id);
            if (consumable == null)
                return new ApiResponse<ConsumableDto> { Success = false, Message = "Consumable not found.", StatusCode = (int)HttpStatusCode.NotFound };

            consumable.Name = request.Name;
            consumable.Description = request.Description;
            consumable.Unit = request.Unit;
            consumable.UnitPrice = request.UnitPrice;
            consumable.MinimumStockLevel = request.MinimumStockLevel;
            consumable.Source = request.Source;
            consumable.IsActive = request.IsActive;

            await _consumableRepository.UpdateAsync(consumable);
            return new ApiResponse<ConsumableDto> { Success = true, Data = MapToDto(consumable), Message = SuccessMessages.UPDATED_SUCCESS, StatusCode = (int)HttpStatusCode.OK };
        }

        public async Task<ApiResponse> DeleteConsumableAsync(int id)
        {
            var consumable = await _consumableRepository.GetByIdAsync(id);
            if (consumable == null)
                return new ApiResponse { Success = false, Message = "Consumable not found.", StatusCode = (int)HttpStatusCode.NotFound };

            await _consumableRepository.DeleteAsync(consumable);
            return new ApiResponse { Success = true, Message = SuccessMessages.DELETED_SUCCESS, StatusCode = (int)HttpStatusCode.OK };
        }

        public async Task<ApiResponse<ConsumableDto>> AddStockAsync(int id, AddStockDto request)
        {
            var consumable = await _consumableRepository.GetByIdAsync(id);
            if (consumable == null)
                return new ApiResponse<ConsumableDto> { Success = false, Message = "Consumable not found.", StatusCode = (int)HttpStatusCode.NotFound };

            consumable.StockQuantity += request.QuantityToAdd;
            await _consumableRepository.UpdateAsync(consumable);
            return new ApiResponse<ConsumableDto> { Success = true, Data = MapToDto(consumable), Message = "Stock added successfully.", StatusCode = (int)HttpStatusCode.OK };
        }

        public async Task<ApiResponse<BulkUploadResponseDto>> BulkUploadConsumablesAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return new ApiResponse<BulkUploadResponseDto> { Success = false, Message = "File is empty.", StatusCode = (int)HttpStatusCode.BadRequest };

            var response = new BulkUploadResponseDto();
            var consumablesToCreate = new List<Consumable>();

            using (var stream = new MemoryStream())
            {
                await file.CopyToAsync(stream);
                using (var workbook = new XLWorkbook(stream))
                {
                    var worksheet = workbook.Worksheets.FirstOrDefault();
                    if (worksheet == null) return new ApiResponse<BulkUploadResponseDto> { Success = false, Message = "Excel file is empty or invalid.", StatusCode = (int)HttpStatusCode.BadRequest };

                    var rowCount = worksheet.RowsUsed().Count();
                    response.TotalRecords = rowCount > 1 ? rowCount - 1 : 0;

                    for (int i = 2; i <= rowCount; i++)
                    {
                        var row = worksheet.Row(i);
                        try
                        {
                            var name = row.Cell(1).GetValue<string>();
                            if (string.IsNullOrWhiteSpace(name))
                                throw new Exception("Consumable Name is required.");

                            var consumable = new Consumable
                            {
                                Name = name,
                                Description = row.Cell(2).GetValue<string>(),
                                Unit = row.Cell(3).GetValue<string>(),
                                UnitPrice = row.Cell(4).GetValue<decimal>(),
                                StockQuantity = row.Cell(5).GetValue<int>(),
                                MinimumStockLevel = row.Cell(6).GetValue<int>(),
                                Source = (ConsumableSource)row.Cell(7).GetValue<int>(),
                                IsActive = true
                            };
                            consumablesToCreate.Add(consumable);
                        }
                        catch (Exception ex)
                        {
                            response.FailedImports++;
                            response.FailedRecords.Add(new FailedRecordDto { RowNumber = i, ErrorMessage = ex.Message, RecordData = row.CellsUsed().Select(c => c.Value.ToString()).ToList() });
                        }
                    }
                }
            }

            if (consumablesToCreate.Any())
            {
                await _context.Consumables.AddRangeAsync(consumablesToCreate);
                await _context.SaveChangesAsync();
                response.SuccessfulImports = consumablesToCreate.Count;
            }

            return new ApiResponse<BulkUploadResponseDto> { Success = true, Data = response, Message = "Bulk upload process completed.", StatusCode = (int)HttpStatusCode.OK };
        }

        private ConsumableDto MapToDto(Consumable consumable)
        {
            return new ConsumableDto
            {
                Id = consumable.Id,
                Name = consumable.Name,
                Description = consumable.Description,
                Unit = consumable.Unit,
                UnitPrice = consumable.UnitPrice,
                StockQuantity = consumable.StockQuantity,
                MinimumStockLevel = consumable.MinimumStockLevel,
                Source = consumable.Source,
                IsActive = consumable.IsActive
            };
        }
    }
}
