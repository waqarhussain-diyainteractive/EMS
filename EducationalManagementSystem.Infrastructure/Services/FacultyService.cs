using ClosedXML.Excel;
using EducationalManagementSystem.Application.IRepositories;
using EducationalManagementSystem.Application.Services;
using EducationalManagementSystem.Application.Utils;
using EducationalManagementSystem.Domain.Entities;
using EducationalManagementSystem.Domain.Enums;
using EducationalManagementSystem.Infrastructure.Data;
using EducationalManagementSystem.Shared.Constants;
using EducationalManagementSystem.Shared.DTOs.Common;
using EducationalManagementSystem.Shared.DTOs.Faculty;
using EducationalManagementSystem.Shared.DTOs.User;
using EducationalManagementSystem.Shared.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Security.Claims;
using System.Text.RegularExpressions;

namespace EducationalManagementSystem.Infrastructure.Services
{
    public class FacultyService : IFacultyService
    {
        private readonly IUserRepository _userRepository;
        private readonly IFacultyRepository _facultyRepository;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly ApplicationDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public FacultyService(
            IUserRepository userRepository,
            IFacultyRepository facultyRepository,
            IWebHostEnvironment webHostEnvironment,
            ApplicationDbContext context,
            IHttpContextAccessor httpContextAccessor)
        {
            _userRepository = userRepository;
            _facultyRepository = facultyRepository;
            _webHostEnvironment = webHostEnvironment;
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<ApiResponse<FacultyDto>> CreateFacultyAsync(CreateFacultyDto request)
        {
            // Auto-generate credentials if not provided
            if (string.IsNullOrWhiteSpace(request.Email))
            {
                var sanitizedName = Regex.Replace(request.Name.ToLower(), @"\s+", ".");
                request.Email = $"{sanitizedName}@mailinator.com";
            }
            if (string.IsNullOrWhiteSpace(request.Password))
            {
                var sanitizedName = Regex.Replace(request.Name.ToLower(), @"\s+", ".");
                request.Password = $"{sanitizedName}@123";
            }

            if (!await _userRepository.IsEmailUniqueAsync(request.Email))
                return new ApiResponse<FacultyDto> { Success = false, Message = ErrorMessages.EMAIL_ALREADY_EXISTS, StatusCode = (int)HttpStatusCode.BadRequest };
            if (!await _userRepository.IsPhoneNumberUniqueAsync(request.PhoneNumber))
                return new ApiResponse<FacultyDto> { Success = false, Message = ErrorMessages.PHONE_ALREADY_EXISTS, StatusCode = (int)HttpStatusCode.BadRequest };
            if (!await _facultyRepository.IsCNICUniqueAsync(request.CNIC))
                return new ApiResponse<FacultyDto> { Success = false, Message = "A faculty member with this CNIC already exists.", StatusCode = (int)HttpStatusCode.BadRequest };

            if (!string.IsNullOrEmpty(request.ReferenceEmployeeId))
            {
                var referrerExists = await _facultyRepository.ExistsAsync(f => f.EmployeeId == request.ReferenceEmployeeId);
                if (!referrerExists)
                {
                    return new ApiResponse<FacultyDto> { Success = false, Message = "The provided Reference Employee ID does not exist.", StatusCode = (int)HttpStatusCode.BadRequest };
                }
            }

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var user = new User
                {
                    Name = request.Name,
                    Email = request.Email,
                    PhoneNumber = request.PhoneNumber,
                    PasswordHash = PasswordHasher.Hash(request.Password),
                    IsActive = false,
                    RoleId = (int)Domain.Enums.UserRole.Faculty
                };
                if (request.ProfilePicture != null)
                {
                    user.ProfilePicture = await SaveProfilePictureAsync(request.ProfilePicture);
                }
                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                var facultyProfile = new Faculty
                {
                    UserId = user.Id,
                    EmployeeId = await GenerateNextEmployeeIdAsync(),
                    CNIC = request.CNIC,
                    DateOfBirth = request.DateOfBirth ?? DateTime.UtcNow.AddYears(-25),
                    Gender = request.Gender,
                    Qualification = request.Qualification ?? "Not Provided",
                    Experience = request.Experience ?? "Not Provided",
                    MaritalStatus = request.MaritalStatus,
                    ReferenceEmployeeId = request.ReferenceEmployeeId,
                    JoiningDate = request.JoiningDate ?? DateTime.UtcNow,
                    Salary = request.Salary ?? 0,
                    Status = FacultyStatus.Active
                };
                _context.Faculties.Add(facultyProfile);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                var fullFaculty = await _facultyRepository.GetFacultyByIdWithUserAsync(facultyProfile.Id);
                return new ApiResponse<FacultyDto> { Success = true, Data = MapFacultyToDto(fullFaculty!), Message = "Faculty created successfully. Account must be verified to be activated.", StatusCode = (int)HttpStatusCode.Created };
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync(); // If anything fails, undo all changes
                return new ApiResponse<FacultyDto> { Success = false, Message = $"An error occurred: {ex.Message}", StatusCode = (int)HttpStatusCode.InternalServerError };
            }
        }

        public async Task<ApiResponse<List<FacultyDto>>> GetAllFacultyAsync(PaginationFilter filter)
        {
            var result = await _facultyRepository.GetPaginatedFacultyAsync(filter);
            var facultyDtos = result.Data.Select(MapFacultyToDto).ToList();
            var paginationInfo = new PaginationInfo
            {
                TotalRecords = result.TotalRecords,
                PageNumber = filter.PageNumber,
                PageSize = filter.PageSize,
                TotalPages = (int)Math.Ceiling(result.TotalRecords / (double)filter.PageSize),
                HasPreviousPage = filter.PageNumber > 1,
                HasNextPage = filter.PageNumber < (int)Math.Ceiling(result.TotalRecords / (double)filter.PageSize)
            };
            return new ApiResponse<List<FacultyDto>> { Success = true, Data = facultyDtos, Pagination = paginationInfo, StatusCode = (int)HttpStatusCode.OK };
        }

        public async Task<ApiResponse<FacultyDto>> GetFacultyByIdAsync(int id)
        {
            var faculty = await _facultyRepository.GetFacultyByIdWithUserAsync(id);
            if (faculty == null)
            {
                return new ApiResponse<FacultyDto> { Success = false, Message = ErrorMessages.FACULTY_NOT_FOUND, StatusCode = (int)HttpStatusCode.NotFound };
            }
            return new ApiResponse<FacultyDto> { Success = true, Data = MapFacultyToDto(faculty), StatusCode = (int)HttpStatusCode.OK };
        }

        public async Task<ApiResponse<FacultyDto>> UpdateFacultyAsync(int id, UpdateFacultyDto request)
        {
            var faculty = await _facultyRepository.GetFacultyByIdWithUserAsync(id);
            if (faculty == null)
            {
                return new ApiResponse<FacultyDto> { Success = false, Message = ErrorMessages.FACULTY_NOT_FOUND, StatusCode = (int)HttpStatusCode.NotFound };
            }

            if (faculty.User.PhoneNumber != request.PhoneNumber && !await _userRepository.IsPhoneNumberUniqueAsync(request.PhoneNumber))
                return new ApiResponse<FacultyDto> { Success = false, Message = ErrorMessages.PHONE_ALREADY_EXISTS, StatusCode = (int)HttpStatusCode.BadRequest };
            if (faculty.EmployeeId != request.EmployeeId && !await _facultyRepository.IsEmployeeIdUniqueAsync(request.EmployeeId))
                return new ApiResponse<FacultyDto> { Success = false, Message = "Employee ID already exists.", StatusCode = (int)HttpStatusCode.BadRequest };
            if (faculty.CNIC != request.CNIC && !await _facultyRepository.IsCNICUniqueAsync(request.CNIC))
                return new ApiResponse<FacultyDto> { Success = false, Message = "A faculty member with this CNIC already exists.", StatusCode = (int)HttpStatusCode.BadRequest };

            if (request.ProfilePicture != null)
            {
                faculty.User.ProfilePicture = await SaveProfilePictureAsync(request.ProfilePicture);
            }

            if (!string.IsNullOrEmpty(request.ReferenceEmployeeId))
            {
                var referrerExists = await _facultyRepository.ExistsAsync(f => f.EmployeeId == request.ReferenceEmployeeId);
                if (!referrerExists)
                {
                    return new ApiResponse<FacultyDto> { Success = false, Message = "The provided Reference Employee ID does not exist.", StatusCode = (int)HttpStatusCode.BadRequest };
                }
            }

            faculty.User.Name = request.Name;
            faculty.User.PhoneNumber = request.PhoneNumber;
            faculty.EmployeeId = request.EmployeeId;
            faculty.CNIC = request.CNIC;
            faculty.DateOfBirth = request.DateOfBirth;
            faculty.Gender = request.Gender;
            faculty.Qualification = request.Qualification;
            faculty.Experience = request.Experience;
            faculty.MaritalStatus = request.MaritalStatus;
            faculty.ReferenceEmployeeId = request.ReferenceEmployeeId;
            faculty.Salary = request.Salary;
            faculty.Status = request.Status;

            if (faculty.Status == FacultyStatus.Active)
                faculty.User.IsActive = true;

            if (faculty.Status != FacultyStatus.Active)
                faculty.User.IsActive = false;

            await _facultyRepository.UpdateAsync(faculty);
            return new ApiResponse<FacultyDto> { Success = true, Data = MapFacultyToDto(faculty), Message = SuccessMessages.UPDATED_SUCCESS, StatusCode = (int)HttpStatusCode.OK };
        }

        public async Task<ApiResponse> DeleteFacultyAsync(int id)
        {
            var faculty = await _facultyRepository.GetFacultyByIdWithUserAsync(id);
            if (faculty == null)
            {
                return new ApiResponse { Success = false, Message = ErrorMessages.FACULTY_NOT_FOUND, StatusCode = (int)HttpStatusCode.NotFound };
            }

            await _userRepository.DeleteAsync(faculty.User);
            return new ApiResponse { Success = true, Message = SuccessMessages.DELETED_SUCCESS, StatusCode = (int)HttpStatusCode.OK };
        }

        public async Task<ApiResponse<List<FacultyBatchDto>>> GetMyBatchesAsync()
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdClaim, out var userId))
            {
                return new ApiResponse<List<FacultyBatchDto>> { Success = false, Message = "Invalid user token.", StatusCode = (int)HttpStatusCode.Unauthorized };
            }

            // --- THIS IS THE FIX ---

            // 1. Get the faculty profile with ALL relevant assignment data included.
            var faculty = await _context.Faculties
                .Include(f => f.FacultyAssignments)       // For specific batch assignments
                    .ThenInclude(fa => fa.TradeBatch)
                        .ThenInclude(tb => tb.ExaminationBoardTrade)
                            .ThenInclude(ebt => ebt.Trade)
                .Include(f => f.FacultyTrades)            // For general trade assignments
                    .ThenInclude(ft => ft.Trade)
                .AsNoTracking()
                .FirstOrDefaultAsync(f => f.UserId == userId);

            if (faculty == null)
            {
                return new ApiResponse<List<FacultyBatchDto>> { Success = false, Message = "Faculty profile not found.", StatusCode = (int)HttpStatusCode.NotFound };
            }

            // 2. Get batches from SPECIFIC active assignments
            var specificBatches = faculty.FacultyAssignments
                .Where(fa => fa.IsActive)
                .Select(fa => fa.TradeBatch);

            // 3. Get batches from GENERAL active assignments
            var assignedTradeIds = faculty.FacultyTrades
                .Where(ft => ft.IsActive)
                .Select(ft => ft.TradeId);

            var generalBatches = await _context.TradeBatches
                .Include(tb => tb.ExaminationBoardTrade.Trade)
                .Where(tb => assignedTradeIds.Contains(tb.ExaminationBoardTrade.TradeId))
                .ToListAsync();

            // 4. Combine the two lists and get the unique set of batches
            //    Using .Union() ensures a batch isn't listed twice if it's assigned both ways.
            var allUniqueBatches = specificBatches.Union(generalBatches).ToList();

            // 5. Create the final DTOs with the student counts
            var batchDtos = allUniqueBatches.Select(tb => new FacultyBatchDto
            {
                Id = tb.Id,
                BatchNumber = tb.BatchNumber,
                TradeName = tb.ExaminationBoardTrade.Trade.Name,
                StudentsCount = _context.StudentProfiles
                    .Count(sp => sp.Status == StudentStatus.Active &&
                                 sp.StudentTrades.Any(st => st.TradeBatchId == tb.Id))
            }).ToList();

            // --- END OF FIX ---

            return new ApiResponse<List<FacultyBatchDto>> { Success = true, Data = batchDtos, StatusCode = (int)HttpStatusCode.OK };
        }

        public async Task<ApiResponse> AssignTradeAsync(int facultyId, AssignTradeDto request)
        {
            // 1. Verify the faculty exists
            var faculty = await _facultyRepository.GetByIdAsync(facultyId);
            if (faculty == null)
            {
                return new ApiResponse { Success = false, Message = "Faculty not found.", StatusCode = (int)HttpStatusCode.NotFound };
            }

            // 2. Verify the trade exists
            var tradeExists = await _context.Trades.AnyAsync(t => t.Id == request.TradeId);
            if (!tradeExists)
            {
                return new ApiResponse { Success = false, Message = "Trade not found.", StatusCode = (int)HttpStatusCode.NotFound };
            }

            // 3. Check if the assignment already exists to prevent duplicates
            var assignmentExists = await _context.FacultyTrades
                .AnyAsync(ft => ft.FacultyId == facultyId && ft.TradeId == request.TradeId);

            if (assignmentExists)
            {
                return new ApiResponse { Success = false, Message = "This trade is already assigned to the faculty member.", StatusCode = (int)HttpStatusCode.BadRequest };
            }

            // 4. Create and save the new assignment
            var facultyTrade = new FacultyTrade
            {
                FacultyId = facultyId,
                TradeId = request.TradeId,
                AssignedDate = DateTime.UtcNow,
                IsActive = true
            };

            _context.FacultyTrades.Add(facultyTrade);
            await _context.SaveChangesAsync();

            return new ApiResponse { Success = true, Message = "Trade assigned successfully.", StatusCode = (int)HttpStatusCode.OK };
        }

        public async Task<ApiResponse<List<FacultyAssignmentDto>>> GetAssignmentsAsync(int facultyId)
        {
            // Get General assignments from FacultyTrade
            var generalAssignments = await _context.FacultyTrades
                .Include(ft => ft.Trade)
                .Where(ft => ft.FacultyId == facultyId)
                .Select(ft => new FacultyAssignmentDto
                {
                    AssignmentId = ft.Id,
                    AssignmentType = "General",
                    TradeName = ft.Trade.Name,
                    BatchNumber = null,
                    IsActive = ft.IsActive
                })
                .ToListAsync();

            // Get Specific assignments from FacultyAssignment
            var specificAssignments = await _context.FacultyAssignments
                .Include(fa => fa.TradeBatch.ExaminationBoardTrade.Trade)
                .Where(fa => fa.FacultyId == facultyId)
                .Select(fa => new FacultyAssignmentDto
                {
                    AssignmentId = fa.Id,
                    AssignmentType = "Specific",
                    TradeName = fa.TradeBatch.ExaminationBoardTrade.Trade.Name,
                    BatchNumber = fa.TradeBatch.BatchNumber,
                    IsActive = fa.IsActive
                })
                .ToListAsync();

            // Combine both lists for the UI
            var allAssignments = generalAssignments.Concat(specificAssignments).OrderBy(a => a.TradeName).ToList();

            return new ApiResponse<List<FacultyAssignmentDto>> { Success = true, Data = allAssignments };
        }

        public async Task<ApiResponse> CreateAssignmentAsync(int facultyId, CreateAssignmentDto request)
        {
            // --- THIS IS THE FIX ---

            if (request.TradeBatchId.HasValue) // Logic for Specific (Batch) Assignment
            {
                var existingSpecific = await _context.FacultyAssignments
                    .IgnoreQueryFilters() // Find ALL records, including soft-deleted ones
                    .FirstOrDefaultAsync(fa => fa.FacultyId == facultyId && fa.TradeBatchId == request.TradeBatchId.Value);

                if (existingSpecific != null)
                {
                    if (existingSpecific.IsDeleted) // It was permanently deleted before
                    {
                        return new ApiResponse { Success = false, Message = "This assignment was previously deleted and cannot be re-assigned. Contact an admin.", StatusCode = 400 };
                    }
                    if (!existingSpecific.IsActive) // It was made inactive, so reactivate it
                    {
                        existingSpecific.IsActive = true;
                        await _context.SaveChangesAsync();
                        return new ApiResponse { Success = true, Message = "Previously inactive assignment has been reactivated." };
                    }
                    return new ApiResponse { Success = false, Message = "This specific batch is already actively assigned.", StatusCode = 400 };
                }

                // If no record was found at all, create a new one
                _context.FacultyAssignments.Add(new FacultyAssignment { FacultyId = facultyId, TradeBatchId = request.TradeBatchId.Value, IsActive = true });
            }
            else // Logic for General (Trade) Assignment
            {
                var existingGeneral = await _context.FacultyTrades
                    .IgnoreQueryFilters() // Find ALL records, including soft-deleted ones
                    .FirstOrDefaultAsync(ft => ft.FacultyId == facultyId && ft.TradeId == request.TradeId);

                if (existingGeneral != null)
                {
                    if (existingGeneral.IsDeleted) // It was permanently deleted before
                    {
                        return new ApiResponse { Success = false, Message = "This trade assignment was previously deleted and cannot be re-assigned. Contact an admin.", StatusCode = 400 };
                    }
                    if (!existingGeneral.IsActive) // It was made inactive, so reactivate it
                    {
                        existingGeneral.IsActive = true;
                        existingGeneral.AssignedDate = DateTime.UtcNow;
                        await _context.SaveChangesAsync();
                        return new ApiResponse { Success = true, Message = "Previously inactive assignment has been reactivated." };
                    }
                    return new ApiResponse { Success = false, Message = "This trade is already actively assigned.", StatusCode = 400 };
                }

                // If no record was found at all, create a new one
                _context.FacultyTrades.Add(new FacultyTrade { FacultyId = facultyId, TradeId = request.TradeId, AssignedDate = DateTime.UtcNow, IsActive = true });
            }

            await _context.SaveChangesAsync();
            return new ApiResponse { Success = true, Message = "Assignment created successfully." };
        }

        public async Task<ApiResponse> DeleteAssignmentAsync(int assignmentId, string assignmentType)
        {
            if (assignmentType.Equals("Specific", StringComparison.OrdinalIgnoreCase))
            {
                var assignment = await _context.FacultyAssignments.FindAsync(assignmentId);
                if (assignment == null) return new ApiResponse { Success = false, Message = "Assignment not found.", StatusCode = 404 };
                _context.FacultyAssignments.Remove(assignment);
            }
            else if (assignmentType.Equals("General", StringComparison.OrdinalIgnoreCase))
            {
                var assignment = await _context.FacultyTrades.FindAsync(assignmentId);
                if (assignment == null) return new ApiResponse { Success = false, Message = "Assignment not found.", StatusCode = 404 };
                _context.FacultyTrades.Remove(assignment);
            }
            else
            {
                return new ApiResponse { Success = false, Message = "Invalid assignment type.", StatusCode = 400 };
            }

            await _context.SaveChangesAsync();
            return new ApiResponse { Success = true, Message = "Assignment removed." };
        }

        public async Task<ApiResponse> DeactivateAssignmentAsync(int assignmentId, string assignmentType)
        {
            await SetAssignmentStatusAsync(assignmentId, assignmentType, false);
            return new ApiResponse { Success = true, Message = "Assignment has been made inactive." };
        }

        public async Task<ApiResponse> ReactivateAssignmentAsync(int assignmentId, string assignmentType)
        {
            await SetAssignmentStatusAsync(assignmentId, assignmentType, true);
            return new ApiResponse { Success = true, Message = "Assignment has been reactivated." };
        }

        public async Task<ApiResponse<BulkUploadResponseDto>> BulkUploadFacultyAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return new ApiResponse<BulkUploadResponseDto> { Success = false, Message = "File not selected or is empty.", StatusCode = (int)HttpStatusCode.BadRequest };

            var response = new BulkUploadResponseDto();
            var facultyToCreate = new List<Faculty>();
            var usersToCreate = new List<User>();

            using (var stream = new MemoryStream())
            {
                await file.CopyToAsync(stream);
                using (var workbook = new XLWorkbook(stream))
                {
                    var worksheet = workbook.Worksheets.FirstOrDefault();
                    if (worksheet == null)
                        return new ApiResponse<BulkUploadResponseDto> { Success = false, Message = "Excel file is empty or invalid.", StatusCode = (int)HttpStatusCode.BadRequest };

                    var rowCount = worksheet.RowsUsed().Count();
                    response.TotalRecords = rowCount > 1 ? rowCount - 1 : 0;

                    for (int i = 3; i <= rowCount; i++)
                    {
                        var row = worksheet.Row(i);
                        try
                        {
                            // --- Read all 12 columns from the Excel file ---
                            var employeeId = row.Cell(1).GetValue<string>();
                            var name = row.Cell(2).GetValue<string>();
                            var phone = row.Cell(3).GetValue<string>();
                            var cnic = row.Cell(4).GetValue<string>();
                            var qualification = row.Cell(5).GetValue<string>();
                            var experience = row.Cell(6).GetValue<string>();
                            var genderStr = row.Cell(7).GetValue<string>();
                            var dateOfBirth = row.Cell(8).GetValue<DateTime?>();
                            var joiningDate = row.Cell(9).GetValue<DateTime?>();
                            var salary = row.Cell(10).GetValue<decimal?>();
                            var maritalStatusStr = row.Cell(11).GetValue<string>();
                            var referenceEmployeeId = row.Cell(12).GetValue<string>();

                            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(phone) || string.IsNullOrWhiteSpace(employeeId))
                                throw new Exception("Name, Phone, and EmployeeId are required.");

                            // --- Validation ---
                            if (!await _userRepository.IsPhoneNumberUniqueAsync(phone) || usersToCreate.Any(u => u.PhoneNumber == phone))
                                throw new Exception($"Phone number '{phone}' already exists.");
                            if (!await _facultyRepository.IsEmployeeIdUniqueAsync(employeeId) || facultyToCreate.Any(f => f.EmployeeId == employeeId))
                                throw new Exception($"Employee ID '{employeeId}' already exists.");
                            if (!string.IsNullOrEmpty(cnic) && (!await _facultyRepository.IsCNICUniqueAsync(cnic) || facultyToCreate.Any(f => f.CNIC == cnic)))
                                throw new Exception($"CNIC '{cnic}' already exists.");
                            if (!string.IsNullOrEmpty(referenceEmployeeId) && !await _facultyRepository.ExistsAsync(f => f.EmployeeId == referenceEmployeeId))
                                throw new Exception($"Reference Employee ID '{referenceEmployeeId}' not found.");

                            // --- Enum Parsing ---
                            if (!Enum.TryParse<Gender>(genderStr, true, out var gender))
                                gender = Gender.Other; // Default value
                            if (!Enum.TryParse<MaritalStatus>(maritalStatusStr, true, out var maritalStatus))
                                maritalStatus = MaritalStatus.Unmarried; // Default value

                            // --- Auto-generate credentials ---
                            var sanitizedName = Regex.Replace(name.ToLower(), @"\s+", ".").Split('.').FirstOrDefault() ?? "user";
                            var email = $"{sanitizedName}.{employeeId.ToLower()}@mailinator.com";
                            var password = $"{sanitizedName}@123";

                            if (!await _userRepository.IsEmailUniqueAsync(email) || usersToCreate.Any(u => u.Email == email))
                                throw new Exception($"Generated email '{email}' already exists.");

                            var user = new User
                            {
                                Name = name,
                                Email = email,
                                PhoneNumber = phone,
                                PasswordHash = PasswordHasher.Hash(password),
                                RoleId = (int)Domain.Enums.UserRole.Faculty,
                                IsActive = true
                            };
                            usersToCreate.Add(user);

                            var faculty = new Faculty
                            {
                                User = user,
                                EmployeeId = employeeId,
                                CNIC = cnic,
                                Qualification = qualification,
                                Experience = experience,
                                Gender = gender,
                                DateOfBirth = dateOfBirth,
                                JoiningDate = joiningDate,
                                Salary = salary,
                                MaritalStatus = maritalStatus,
                                ReferenceEmployeeId = string.IsNullOrWhiteSpace(referenceEmployeeId) ? null : referenceEmployeeId,
                                Status = FacultyStatus.Active
                            };
                            facultyToCreate.Add(faculty);
                        }
                        catch (Exception ex)
                        {
                            response.FailedImports++;
                            response.FailedRecords.Add(new FailedRecordDto { RowNumber = i, ErrorMessage = ex.Message });
                        }
                    }
                }
            }

            if (facultyToCreate.Any())
            {
                using (var transaction = await _context.Database.BeginTransactionAsync())
                {
                    try
                    {
                        await _context.Users.AddRangeAsync(usersToCreate);
                        await _context.Faculties.AddRangeAsync(facultyToCreate);
                        await _context.SaveChangesAsync();
                        await transaction.CommitAsync();
                        response.SuccessfulImports = facultyToCreate.Count;
                    }
                    catch (Exception ex)
                    {
                        await transaction.RollbackAsync();
                        return new ApiResponse<BulkUploadResponseDto> { Success = false, Message = $"A critical error occurred: {ex.Message}", Data = response, StatusCode = (int)HttpStatusCode.InternalServerError };
                    }
                }
            }

            return new ApiResponse<BulkUploadResponseDto> { Success = true, Data = response, Message = "Bulk upload process completed.", StatusCode = (int)HttpStatusCode.OK };
        }

        #region Helper Methods
        private async Task<string> SaveProfilePictureAsync(IFormFile file)
        {
            string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images", "profiles");
            if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);
            string uniqueFileName = $"{Guid.NewGuid()}_{file.FileName}";
            string filePath = Path.Combine(uploadsFolder, uniqueFileName);
            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }
            return $"/images/profiles/{uniqueFileName}";
        }

        private UserDto MapUserToDto(User user)
        {
            return new UserDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                Role = user.Role.Name,
                IsActive = user.IsActive,
                ProfilePicture = user.ProfilePicture,
                LastLoginAt = user.LastLoginAt
            };
        }

        private FacultyDto MapFacultyToDto(Faculty faculty)
        {
            var generalAssignments = faculty.FacultyTrades
                .Where(ft => ft.IsActive)
                .Select(ft => new FacultyAssignmentDto
                {
                    AssignmentType = "General",
                    TradeName = ft.Trade.Name
                });

                // Get specific assignments
             var specificAssignments = faculty.FacultyAssignments
                .Where(fa => fa.IsActive)
                .Select(fa => new FacultyAssignmentDto
                {
                    AssignmentType = "Specific",
                    TradeName = fa.TradeBatch.ExaminationBoardTrade.Trade.Name,
                    BatchNumber = fa.TradeBatch.BatchNumber
                });

            return new FacultyDto
            {
                Id = faculty.Id,
                EmployeeId = faculty.EmployeeId,
                CNIC = faculty.CNIC,
                DateOfBirth = faculty.DateOfBirth,
                Gender = faculty.Gender,
                Qualification = faculty.Qualification,
                Experience = faculty.Experience,
                MaritalStatus = faculty.MaritalStatus,
                ReferenceEmployeeId = faculty.ReferenceEmployeeId,
                JoiningDate = faculty.JoiningDate,
                Salary = faculty.Salary,
                Status = faculty.Status,
                User = MapUserToDto(faculty.User),
                Assignments = generalAssignments.Concat(specificAssignments).ToList()
            };
        }

        private async Task<string> GenerateNextEmployeeIdAsync()
        {
            const string prefix = "EMP-";
            var lastEmployeeId = await _context.Faculties
                .Select(f => f.EmployeeId)
                .ToListAsync();

            if (!lastEmployeeId.Any())
            {
                return $"{prefix}001";
            }

            int maxId = 0;
            foreach (var id in lastEmployeeId)
            {
                if (id.StartsWith(prefix))
                {
                    if (int.TryParse(id.Substring(prefix.Length), out int numericId))
                    {
                        if (numericId > maxId)
                        {
                            maxId = numericId;
                        }
                    }
                }
            }

            return $"{prefix}{(maxId + 1):D3}";
        }

        private async Task SetAssignmentStatusAsync(int assignmentId, string assignmentType, bool isActive)
        {
            if (assignmentType.Equals("Specific", StringComparison.OrdinalIgnoreCase))
            {
                var assignment = await _context.FacultyAssignments.FindAsync(assignmentId);
                if (assignment != null) assignment.IsActive = isActive;
            }
            else if (assignmentType.Equals("General", StringComparison.OrdinalIgnoreCase))
            {
                var assignment = await _context.FacultyTrades.FindAsync(assignmentId);
                if (assignment != null) assignment.IsActive = isActive;
            }
            await _context.SaveChangesAsync();
        }


        #endregion
    }
}