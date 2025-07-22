using ClosedXML.Excel;
using DocumentFormat.OpenXml.Wordprocessing;
using EducationalManagementSystem.Application.IRepositories;
using EducationalManagementSystem.Application.Services;
using EducationalManagementSystem.Application.Utils;
using EducationalManagementSystem.Domain.Entities;
using EducationalManagementSystem.Domain.Enums;
using EducationalManagementSystem.Infrastructure.Data;
using EducationalManagementSystem.Shared.Constants;
using EducationalManagementSystem.Shared.DTOs.Common;
using EducationalManagementSystem.Shared.DTOs.Student;
using EducationalManagementSystem.Shared.DTOs.User;
using EducationalManagementSystem.Shared.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System.Net;
using System.Security.Claims;
using System.Text.RegularExpressions;

namespace EducationalManagementSystem.Infrastructure.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentUserRepository _studentUserRepository;
        private readonly IStudentProfileRepository _studentProfileRepository;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ApplicationDbContext _context;

        public StudentService(
            IStudentUserRepository studentUserRepository,
            IStudentProfileRepository studentProfileRepository,
            IWebHostEnvironment webHostEnvironment,
            IHttpContextAccessor httpContextAccessor,
            ApplicationDbContext context)
        {
            _studentUserRepository = studentUserRepository;
            _studentProfileRepository = studentProfileRepository;
            _webHostEnvironment = webHostEnvironment;
            _httpContextAccessor = httpContextAccessor;
            _context = context;
        }

        public async Task<ApiResponse<StudentDto>> CreateStudentAsync(CreateStudentDto request)
        {
            // Auto-generate email if not provided
            if (string.IsNullOrWhiteSpace(request.Email))
            {
                var sanitizedName = Regex.Replace(request.Name.ToLower(), @"\s+", ".");
                request.Email = $"{sanitizedName}@mailinator.com";
            }
            // Use phone number as password if not provided
            if (string.IsNullOrWhiteSpace(request.Password))
            {
                request.Password = request.PhoneNumber;
            }

            if (!await _studentUserRepository.IsEmailUniqueAsync(request.Email))
                return new ApiResponse<StudentDto> { Success = false, Message = ErrorMessages.EMAIL_ALREADY_EXISTS, StatusCode = (int)HttpStatusCode.BadRequest };
            if (!await _studentUserRepository.IsPhoneNumberUniqueAsync(request.PhoneNumber))
                return new ApiResponse<StudentDto> { Success = false, Message = ErrorMessages.PHONE_ALREADY_EXISTS, StatusCode = (int)HttpStatusCode.BadRequest };
            if (!await _studentProfileRepository.IsCNICUniqueAsync(request.CNIC))
                return new ApiResponse<StudentDto> { Success = false, Message = "A student with this CNIC already exists.", StatusCode = (int)HttpStatusCode.BadRequest };

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var studentUser = new StudentUser
                {
                    Email = request.Email,
                    PhoneNumber = request.PhoneNumber,
                    PasswordHash = PasswordHasher.Hash(request.Password),
                    IsActive = false,
                    IsPhoneVerified = false
                };
                if (request.ProfilePicture != null)
                {
                    studentUser.ProfilePicture = await SaveProfilePictureAsync(request.ProfilePicture);
                }
                _context.StudentUsers.Add(studentUser);
                await _context.SaveChangesAsync();

                var studentProfile = new StudentProfile
                {
                    StudentUserId = studentUser.Id,
                    Name = request.Name,
                    CNIC = request.CNIC,
                    NicIssueDate = request.DatofIssue,
                    DateOfBirth = request.DateOfBirth,
                    PlaceOfBirth = request.PlaceOfBirth,
                    Gender = request.Gender,
                    Qualification = request.Qualification,
                    LastSchoolAttended = request.LastSchoolAttended,
                    FatherName = request.FatherName,
                    FatherCNIC = request.FatherCNIC,
                    FatherPhoneNumber = request.FatherPhoneNumber,
                    FatherProfession = request.FatherProfession,
                    FatherWorkAddress = request.FatherWorkAddress,
                    Address = request.Address,
                    Session = request.Session,
                    EnrollmentDate = DateTime.UtcNow
                };
                _context.StudentProfiles.Add(studentProfile);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                var fullProfile = await _studentProfileRepository.GetStudentByIdWithUserAsync(studentProfile.Id);
                return new ApiResponse<StudentDto>
                {
                    Success = true,
                    Data = MapStudentToDto(fullProfile!),
                    Message = "Student registered successfully. Account is inactive until admission fee is paid.",
                    StatusCode = (int)HttpStatusCode.Created
                };
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return new ApiResponse<StudentDto> { Success = false, Message = $"An error occurred: {ex.Message}", StatusCode = (int)HttpStatusCode.InternalServerError };
            }
        }

        public async Task<ApiResponse<List<StudentDto>>> GetAllStudentsAsync(PaginationFilter filter)
        {
            // This can be enhanced with DB-level pagination later
            var students = await _studentProfileRepository.GetAllStudentsWithUserAsync();
            var studentDtos = students.Select(MapStudentToDto).ToList();
            var pagedData = studentDtos.Skip((filter.PageNumber - 1) * filter.PageSize).Take(filter.PageSize).ToList();
            return new ApiResponse<List<StudentDto>> { Success = true, Data = pagedData, StatusCode = (int)HttpStatusCode.OK };
        }

        public async Task<ApiResponse<StudentDto>> GetStudentByIdAsync(int id)
        {
            var student = await _studentProfileRepository.GetStudentByIdWithUserAsync(id);
            if (student == null)
                return new ApiResponse<StudentDto> { Success = false, Message = ErrorMessages.STUDENT_NOT_FOUND, StatusCode = (int)HttpStatusCode.NotFound };
            return new ApiResponse<StudentDto> { Success = true, Data = MapStudentToDto(student), StatusCode = (int)HttpStatusCode.OK };
        }

        public async Task<ApiResponse<StudentDto>> UpdateStudentAsync(int id, UpdateStudentDto request)
        {
            var studentProfile = await _studentProfileRepository.GetStudentByIdWithUserAsync(id);
            if (studentProfile == null)
                return new ApiResponse<StudentDto> { Success = false, Message = ErrorMessages.STUDENT_NOT_FOUND, StatusCode = (int)HttpStatusCode.NotFound };

            if (studentProfile.CNIC != request.CNIC && !await _studentProfileRepository.IsCNICUniqueAsync(request.CNIC))
                return new ApiResponse<StudentDto> { Success = false, Message = "A student with this CNIC already exists.", StatusCode = (int)HttpStatusCode.BadRequest };

            if (studentProfile.StudentUser.PhoneNumber != request.PhoneNumber && !await _studentUserRepository.IsPhoneNumberUniqueAsync(request.PhoneNumber))
                return new ApiResponse<StudentDto> { Success = false, Message = ErrorMessages.PHONE_ALREADY_EXISTS, StatusCode = (int)HttpStatusCode.BadRequest };

            if (request.ProfilePicture != null)
            {
                studentProfile.StudentUser.ProfilePicture = await SaveProfilePictureAsync(request.ProfilePicture);
            }

            studentProfile.Name = request.Name;
            studentProfile.StudentUser.PhoneNumber = request.PhoneNumber;

            await _studentProfileRepository.UpdateAsync(studentProfile);
            return new ApiResponse<StudentDto> { Success = true, Data = MapStudentToDto(studentProfile), Message = SuccessMessages.UPDATED_SUCCESS, StatusCode = (int)HttpStatusCode.OK };
        }

        public async Task<ApiResponse> DeleteStudentAsync(int id)
        {
            var studentProfile = await _studentProfileRepository.GetStudentByIdWithUserAsync(id);
            if (studentProfile == null)
                return new ApiResponse { Success = false, Message = ErrorMessages.STUDENT_NOT_FOUND, StatusCode = (int)HttpStatusCode.NotFound };

            // Deactivate the user account and soft-delete the profile
            studentProfile.StudentUser.IsActive = false;
            await _studentUserRepository.UpdateAsync(studentProfile.StudentUser);
            await _studentProfileRepository.DeleteAsync(studentProfile);

            return new ApiResponse { Success = true, Message = "Student deactivated and profile deleted.", StatusCode = (int)HttpStatusCode.OK };
        }

        public async Task<ApiResponse<string>> UploadProfilePictureAsync(IFormFile file)
        {
            var currentUserId = GetCurrentStudentUserId();
            if (currentUserId == null)
                return new ApiResponse<string> { Success = false, Message = "Invalid user token.", StatusCode = (int)HttpStatusCode.Unauthorized };

            var studentUser = await _studentUserRepository.GetByIdAsync(currentUserId.Value);
            if (studentUser == null)
                return new ApiResponse<string> { Success = false, Message = ErrorMessages.USER_NOT_FOUND, StatusCode = (int)HttpStatusCode.NotFound };

            if (!studentUser.IsActive)
                return new ApiResponse<string> { Success = false, Message = "Your account is deactivated.", StatusCode = (int)HttpStatusCode.Forbidden };

            var fileUrlPath = await SaveProfilePictureAsync(file);
            studentUser.ProfilePicture = fileUrlPath;
            await _studentUserRepository.UpdateAsync(studentUser);

            return new ApiResponse<string> { Success = true, Data = fileUrlPath, Message = "Profile picture updated successfully.", StatusCode = (int)HttpStatusCode.OK };
        }

        public async Task<ApiResponse<BulkUploadResponseDto>> BulkUploadStudentsAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return new ApiResponse<BulkUploadResponseDto> { Success = false, Message = "File not selected or is empty.", StatusCode = (int)HttpStatusCode.BadRequest };

            var response = new BulkUploadResponseDto();
            var studentUsersToCreate = new List<StudentUser>();
            var studentProfilesToCreate = new List<StudentProfile>();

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
                            var phone = row.Cell(2).GetValue<string>();
                            var cnic = row.Cell(3).GetValue<string>();

                            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(phone)) throw new Exception("Name and Phone Number are required.");

                            var sanitizedName = Regex.Replace(name.ToLower(), @"\s+", ".");
                            var tempEmail = $"{sanitizedName}{i}@mailinator.com";
                            var tempPassword = phone;

                            if (!await _studentUserRepository.IsEmailUniqueAsync(tempEmail) || studentUsersToCreate.Any(u => u.Email == tempEmail)) throw new Exception($"Generated email '{tempEmail}' already exists.");
                            if (!await _studentUserRepository.IsPhoneNumberUniqueAsync(phone) || studentUsersToCreate.Any(u => u.PhoneNumber == phone)) throw new Exception($"Phone number '{phone}' already exists.");
                            if (!await _studentProfileRepository.IsCNICUniqueAsync(cnic) || studentProfilesToCreate.Any(p => p.CNIC == cnic)) throw new Exception($"CNIC '{cnic}' already exists.");

                            var user = new StudentUser
                            {
                                Email = tempEmail,
                                PhoneNumber = phone,
                                PasswordHash = PasswordHasher.Hash(tempPassword),
                                IsActive = false,
                                IsPhoneVerified = false
                            };
                            studentUsersToCreate.Add(user);

                            var profile = new StudentProfile
                            {
                                StudentUser = user,
                                Name = name,
                                CNIC = cnic,
                                NicIssueDate = row.Cell(4).GetValue<DateTime?>(),
                                DateOfBirth = row.Cell(5).GetValue<DateTime>(),
                                PlaceOfBirth = row.Cell(6).GetValue<string>(),
                                Gender = (Gender)row.Cell(7).GetValue<int>(),
                                Qualification = row.Cell(8).GetValue<string>(),
                                LastSchoolAttended = row.Cell(9).GetValue<string>(),
                                FatherName = row.Cell(10).GetValue<string>(),
                                FatherCNIC = row.Cell(11).GetValue<string>(),
                                FatherPhoneNumber = row.Cell(12).GetValue<string>(),
                                FatherProfession = row.Cell(13).GetValue<string>(),
                                FatherWorkAddress = row.Cell(14).GetValue<string>(),
                                Address = row.Cell(15).GetValue<string>(),
                                Session = (Session)row.Cell(16).GetValue<int>(),
                                EnrollmentDate = DateTime.UtcNow,
                                Status = StudentStatus.Pending
                            };
                            studentProfilesToCreate.Add(profile);
                        }
                        catch (Exception ex)
                        {
                            response.FailedImports++;
                            response.FailedRecords.Add(new FailedRecordDto { RowNumber = i, ErrorMessage = ex.Message, RecordData = row.CellsUsed().Select(c => c.Value.ToString()).ToList() });
                        }
                    }
                }
            }

            if (studentUsersToCreate.Any())
            {
                using (var transaction = await _context.Database.BeginTransactionAsync())
                {
                    try
                    {
                        await _context.StudentUsers.AddRangeAsync(studentUsersToCreate);
                        await _context.SaveChangesAsync();
                        await _context.StudentProfiles.AddRangeAsync(studentProfilesToCreate);
                        await _context.SaveChangesAsync();
                        await transaction.CommitAsync();
                        response.SuccessfulImports = studentUsersToCreate.Count;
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

        private int? GetCurrentStudentUserId()
        {
            var userType = _httpContextAccessor.HttpContext?.User?.FindFirstValue("userType");
            if (userType != "Student") return null;
            var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(userIdClaim, out var userId) ? userId : null;
        }

        private StudentDto MapStudentToDto(StudentProfile profile)
        {
            return new StudentDto
            {
                Id = profile.Id,
                Name = profile.Name,
                GRNumber = profile.GRNumber,
                CNIC = profile.CNIC,
                DateOfBirth = profile.DateOfBirth,
                Gender = profile.Gender,
                FatherName = profile.FatherName,
                Address = profile.Address,
                Qualification = profile.Qualification,
                EnrollmentDate = profile.EnrollmentDate,
                Status = profile.Status,
                IsFeePaid = profile.IsFeePaid,
                Session = profile.Session,
                NicIssueDate = profile.NicIssueDate,
                PlaceOfBirth = profile.PlaceOfBirth,
                LastSchoolAttended = profile.LastSchoolAttended,
                FatherCNIC = profile.FatherCNIC,
                FatherPhoneNumber = profile.FatherPhoneNumber,
                FatherProfession = profile.FatherProfession,
                FatherWorkAddress = profile.FatherWorkAddress,
                User = new UserDto
                {
                    Id = profile.StudentUser.Id,
                    Name = profile.Name,
                    Email = profile.StudentUser.Email,
                    PhoneNumber = profile.StudentUser.PhoneNumber,
                    Role = "Student",
                    IsActive = profile.StudentUser.IsActive,
                    ProfilePicture = profile.StudentUser.ProfilePicture,
                    LastLoginAt = profile.StudentUser.LastLoginAt
                }
            };
        }
        #endregion
    }
}
