using ClosedXML.Excel;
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
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Security.Claims;
using System.Text.RegularExpressions;

namespace EducationalManagementSystem.Infrastructure.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentUserRepository _studentUserRepository;
        private readonly IStudentProfileRepository _studentProfileRepository;
        private readonly ITradeBatchRepository _batchRepository;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly ApplicationDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public StudentService(
            IStudentUserRepository studentUserRepository,
            IStudentProfileRepository studentProfileRepository,
            ITradeBatchRepository batchRepository,
            IWebHostEnvironment webHostEnvironment,
            ApplicationDbContext context,
            IHttpContextAccessor httpContextAccessor)
        {
            _studentUserRepository = studentUserRepository;
            _studentProfileRepository = studentProfileRepository;
            _batchRepository = batchRepository;
            _webHostEnvironment = webHostEnvironment;
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<ApiResponse<List<StudentDto>>> GetAllStudentsAsync(StudentPaginationFilter filter)
        {
            var result = await _studentProfileRepository.GetAllStudentsWithUserAsync(filter);
            var studentDtos = result.Data.Select(MapStudentToDto).ToList();
            var paginationInfo = new PaginationInfo
            {
                TotalRecords = result.TotalRecords,
                PageNumber = filter.PageNumber,
                PageSize = filter.PageSize,
                TotalPages = (int)Math.Ceiling(result.TotalRecords / (double)filter.PageSize),
                HasPreviousPage = filter.PageNumber > 1,
                HasNextPage = filter.PageNumber < (int)Math.Ceiling(result.TotalRecords / (double)filter.PageSize)
            };
            return new ApiResponse<List<StudentDto>> { Success = true, Data = studentDtos, Pagination = paginationInfo, StatusCode = (int)HttpStatusCode.OK };
        }

        public async Task<ApiResponse<StudentDto>> GetStudentByIdAsync(int id)
        {
            var student = await _studentProfileRepository.GetStudentByIdWithUserAsync(id);
            if (student == null)
                return new ApiResponse<StudentDto> { Success = false, Message = ErrorMessages.STUDENT_NOT_FOUND, StatusCode = (int)HttpStatusCode.NotFound };
            return new ApiResponse<StudentDto> { Success = true, Data = MapStudentToDto(student), StatusCode = (int)HttpStatusCode.OK };
        }

        public async Task<ApiResponse<StudentDto>> CreateStudentAsync(CreateStudentDto request)
        {
            // Auto-generate credentials if not provided
            if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
            {
                var sanitizedName = Regex.Replace(request.Name.ToLower(), @"\s+", ".").Split('.').FirstOrDefault() ?? "student";
                // Remove all non-digit characters for a clean number
                var sanitizedPhone = Regex.Replace(request.PhoneNumber, @"\D", "");

                if (string.IsNullOrWhiteSpace(request.Email))
                {
                    request.Email = $"{sanitizedName}{sanitizedPhone}@mailinator.com";
                }
                if (string.IsNullOrWhiteSpace(request.Password))
                {
                    request.Password = request.PhoneNumber; // Use phone number as password
                }
            }

            // --- Validation ---
            if (!await _studentUserRepository.IsEmailUniqueAsync(request.Email))
                return new ApiResponse<StudentDto> { Success = false, Message = ErrorMessages.EMAIL_ALREADY_EXISTS, StatusCode = (int)HttpStatusCode.BadRequest };
            if (!await _studentUserRepository.IsPhoneNumberUniqueAsync(request.PhoneNumber))
                return new ApiResponse<StudentDto> { Success = false, Message = ErrorMessages.PHONE_ALREADY_EXISTS, StatusCode = (int)HttpStatusCode.BadRequest };
            if (!string.IsNullOrEmpty(request.CNIC) && !await _studentProfileRepository.IsCNICUniqueAsync(request.CNIC))
                return new ApiResponse<StudentDto> { Success = false, Message = "A student with this CNIC already exists.", StatusCode = (int)HttpStatusCode.BadRequest };
            if (request.TradeBatchIds == null || !request.TradeBatchIds.Any())
                return new ApiResponse<StudentDto> { Success = false, Message = "At least one trade batch must be selected for enrollment.", StatusCode = (int)HttpStatusCode.BadRequest };

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Step 1: Create the StudentUser
                var studentUser = new StudentUser
                {
                    Email = request.Email,
                    PhoneNumber = request.PhoneNumber,
                    PasswordHash = PasswordHasher.Hash(request.Password),
                    IsActive = false, // Inactive until fee payment
                };
                if (request.ProfilePicture != null)
                {
                    studentUser.ProfilePicture = await SaveFileAsync(request.ProfilePicture, "profiles");
                }
                _context.StudentUsers.Add(studentUser);
                await _context.SaveChangesAsync();

                // Step 2: Create the StudentProfile with all fields from the DTO
                var studentProfile = new StudentProfile
                {
                    StudentUserId = studentUser.Id,
                    Name = request.Name,
                    CNIC = request.CNIC,
                    NicIssueDate = request.NicIssueDate,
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
                    EnrollmentDate = DateTime.UtcNow,
                    Status = StudentStatus.Pending
                };
                _context.StudentProfiles.Add(studentProfile);
                await _context.SaveChangesAsync();

                // Step 3: Process and save other documents
                if (request.Documents != null && request.Documents.Any())
                {
                    foreach (var docFile in request.Documents)
                    {
                        var docType = Path.GetFileNameWithoutExtension(docFile.FileName);
                        var filePath = await SaveFileAsync(docFile, "documents");
                        var studentDoc = new StudentDocument
                        {
                            StudentProfileId = studentProfile.Id,
                            DocumentType = docType,
                            FilePath = filePath
                        };
                        _context.StudentDocuments.Add(studentDoc);
                    }
                    await _context.SaveChangesAsync();
                }

                // Step 4: Process Enrollments
                foreach (var batchId in request.TradeBatchIds.Distinct())
                {
                    var tradeBatch = await _context.TradeBatches.FindAsync(batchId);
                    if (tradeBatch == null)
                    {
                        await transaction.RollbackAsync();
                        return new ApiResponse<StudentDto> { Success = false, Message = $"Trade Batch with ID {batchId} not found.", StatusCode = (int)HttpStatusCode.NotFound };
                    }
                    if (tradeBatch.CurrentStudents >= tradeBatch.MaxStudents)
                    {
                        await transaction.RollbackAsync();
                        return new ApiResponse<StudentDto> { Success = false, Message = $"Batch '{tradeBatch.BatchNumber}' is full.", StatusCode = (int)HttpStatusCode.BadRequest };
                    }

                    var enrollment = new StudentTrade
                    {
                        StudentProfileId = studentProfile.Id,
                        TradeBatchId = batchId,
                        EnrollmentDate = DateTime.UtcNow,
                        IsActive = true
                    };
                    _context.StudentTrades.Add(enrollment);
                    tradeBatch.CurrentStudents = (tradeBatch.CurrentStudents ?? 0) + 1;
                }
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

        public async Task<ApiResponse<StudentDto>> UpdateStudentAsync(int id, UpdateStudentDto request)
        {
            var studentProfile = await _context.StudentProfiles
                .Include(p => p.StudentUser)
                .Include(p => p.Documents)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (studentProfile == null)
                return new ApiResponse<StudentDto> { Success = false, Message = ErrorMessages.STUDENT_NOT_FOUND, StatusCode = (int)HttpStatusCode.NotFound };

            // --- Validation ---
            if (studentProfile.CNIC != request.CNIC && !await _studentProfileRepository.IsCNICUniqueAsync(request.CNIC))
                return new ApiResponse<StudentDto> { Success = false, Message = "A student with this CNIC already exists.", StatusCode = (int)HttpStatusCode.BadRequest };

            if (studentProfile.StudentUser.PhoneNumber != request.PhoneNumber && !await _studentUserRepository.IsPhoneNumberUniqueAsync(request.PhoneNumber))
                return new ApiResponse<StudentDto> { Success = false, Message = ErrorMessages.PHONE_ALREADY_EXISTS, StatusCode = (int)HttpStatusCode.BadRequest };

            // **NEW**: Add email uniqueness check
            if (studentProfile.StudentUser.Email != request.Email && !await _studentUserRepository.IsEmailUniqueAsync(request.Email))
                return new ApiResponse<StudentDto> { Success = false, Message = ErrorMessages.EMAIL_ALREADY_EXISTS, StatusCode = (int)HttpStatusCode.BadRequest };

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // --- Map all properties from DTO to entities ---
                studentProfile.Name = request.Name;
                studentProfile.CNIC = request.CNIC;
                studentProfile.NicIssueDate = request.NicIssueDate;
                studentProfile.DateOfBirth = request.DateOfBirth;
                studentProfile.PlaceOfBirth = request.PlaceOfBirth;
                studentProfile.Gender = request.Gender;
                studentProfile.Qualification = request.Qualification;
                studentProfile.LastSchoolAttended = request.LastSchoolAttended;
                studentProfile.Address = request.Address;
                studentProfile.FatherName = request.FatherName;
                studentProfile.FatherCNIC = request.FatherCNIC;
                studentProfile.FatherPhoneNumber = request.FatherPhoneNumber;
                studentProfile.FatherProfession = request.FatherProfession;
                studentProfile.FatherWorkAddress = request.FatherWorkAddress;
                studentProfile.Status = request.Status;

                // Update associated user account
                studentProfile.StudentUser.PhoneNumber = request.PhoneNumber;
                studentProfile.StudentUser.Email = request.Email;

                if (!string.IsNullOrWhiteSpace(request.Password))
                    studentProfile.StudentUser.PasswordHash = PasswordHasher.Hash(request.Password);

                // --- Handle Profile Picture Update ---
                if (request.ProfilePicture != null)
                {
                    DeleteFile(studentProfile.StudentUser.ProfilePicture); // Delete old picture
                    studentProfile.StudentUser.ProfilePicture = await SaveFileAsync(request.ProfilePicture, "profiles");
                }

                // --- Handle Document Deletion ---
                if (request.DocumentIdsToDelete != null && request.DocumentIdsToDelete.Any())
                {
                    var documentsToDelete = studentProfile.Documents
                        .Where(d => request.DocumentIdsToDelete.Contains(d.Id))
                        .ToList();

                    foreach (var doc in documentsToDelete)
                    {
                        DeleteFile(doc.FilePath);
                        _context.StudentDocuments.Remove(doc);
                    }
                }

                // --- Handle New Document Uploads ---
                if (request.NewDocuments != null && request.NewDocuments.Any())
                {
                    foreach (var docFile in request.NewDocuments)
                    {
                        var docType = Path.GetFileNameWithoutExtension(docFile.FileName);
                        var filePath = await SaveFileAsync(docFile, "documents");
                        var studentDoc = new StudentDocument
                        {
                            StudentProfileId = studentProfile.Id,
                            DocumentType = docType,
                            FilePath = filePath
                        };
                        _context.StudentDocuments.Add(studentDoc);
                    }
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                var updatedProfile = await _studentProfileRepository.GetStudentByIdWithUserAsync(id);
                return new ApiResponse<StudentDto> { Success = true, Data = MapStudentToDto(updatedProfile!), Message = SuccessMessages.UPDATED_SUCCESS, StatusCode = (int)HttpStatusCode.OK };
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return new ApiResponse<StudentDto> { Success = false, Message = $"An error occurred during update: {ex.Message}", StatusCode = (int)HttpStatusCode.InternalServerError };
            }
        }

        public async Task<ApiResponse> DeleteStudentAsync(int id)
        {
            var studentProfile = await _studentProfileRepository.GetStudentByIdWithUserAsync(id);
            if (studentProfile == null)
                return new ApiResponse { Success = false, Message = ErrorMessages.STUDENT_NOT_FOUND, StatusCode = (int)HttpStatusCode.NotFound };

            // Soft-delete the student profile
            studentProfile.IsDeleted = true;
            await _studentProfileRepository.UpdateAsync(studentProfile);

            // Deactivate the student user account
            studentProfile.StudentUser.IsDeleted = true;
            await _studentUserRepository.UpdateAsync(studentProfile.StudentUser);

            return new ApiResponse { Success = true, Message = SuccessMessages.DELETED_SUCCESS, StatusCode = (int)HttpStatusCode.OK };
        }

        public async Task<ApiResponse<StudentDto>> UpdateStudentAccountAsync(int studentProfileId, UpdateStudentAccountDto request)
        {
            var profile = await _studentProfileRepository.GetStudentByIdWithUserAsync(studentProfileId);
            if (profile == null)
                return new ApiResponse<StudentDto> { Success = false, Message = ErrorMessages.STUDENT_NOT_FOUND, StatusCode = (int)HttpStatusCode.NotFound };

            var user = profile.StudentUser;
            if (user.Email != request.Email && !await _studentUserRepository.IsEmailUniqueAsync(request.Email))
                return new ApiResponse<StudentDto> { Success = false, Message = ErrorMessages.EMAIL_ALREADY_EXISTS, StatusCode = (int)HttpStatusCode.BadRequest };
            if (user.PhoneNumber != request.PhoneNumber && !await _studentUserRepository.IsPhoneNumberUniqueAsync(request.PhoneNumber))
                return new ApiResponse<StudentDto> { Success = false, Message = ErrorMessages.PHONE_ALREADY_EXISTS, StatusCode = (int)HttpStatusCode.BadRequest };

            user.Email = request.Email;
            user.PhoneNumber = request.PhoneNumber;
            user.IsActive = request.IsActive;

            await _studentUserRepository.UpdateAsync(user);
            return new ApiResponse<StudentDto> { Success = true, Data = MapStudentToDto(profile), Message = "Student account updated successfully.", StatusCode = (int)HttpStatusCode.OK };
        }

        public async Task<ApiResponse<BulkUploadResponseDto>> BulkUploadStudentsAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return new ApiResponse<BulkUploadResponseDto> { Success = false, Message = "File not selected or is empty.", StatusCode = (int)HttpStatusCode.BadRequest };

            var response = new BulkUploadResponseDto();
            var studentUsersToCreate = new List<StudentUser>();
            var studentProfilesToCreate = new List<StudentProfile>();

            // Cache trade batches to reduce database calls inside the loop
            var tradeBatches = await _batchRepository.GetAllAsync();
            var tradeBatchLookup = tradeBatches.ToDictionary(b => b.BatchNumber.ToLower(), b => b.Id);

            // Cache gender string to enum for efficient conversion
            var genderLookup = Enum.GetNames(typeof(Gender)).ToDictionary(s => s, s => (Gender)Enum.Parse(typeof(Gender), s, true));

            var existingGrNumbers = (await _studentProfileRepository.GetAllAsync())
                                .Select(p => p.GRNumber)
                                .Where(gr => !string.IsNullOrEmpty(gr))
                                .ToHashSet();

            // Read and parse all data from the Excel file first
            using (var stream = new MemoryStream())
            {
                await file.CopyToAsync(stream);
                using (var workbook = new XLWorkbook(stream))
                {
                    var worksheet = workbook.Worksheets.FirstOrDefault();
                    if (worksheet == null)
                        return new ApiResponse<BulkUploadResponseDto> { Success = false, Message = "Excel file is empty or invalid.", StatusCode = (int)HttpStatusCode.BadRequest };

                    var rowCount = worksheet.RowsUsed().Count();
                    response.TotalRecords = rowCount > 1 ? rowCount - 2 : 0;

                    for (int i = 3; i <= rowCount; i++) // Assuming data starts from row 3
                    {
                        var row = worksheet.Row(i);
                        var recordData = row.CellsUsed().Select(c => c.Value.ToString()).ToList();

                        try
                        {
                            var grNumber = row.Cell(1).GetValue<string>();
                            var name = row.Cell(2).GetValue<string>();
                            var phoneNumber = row.Cell(3).GetValue<string>();
                            var cnic = row.Cell(4).GetValue<string>();
                            var nicIssueDate = row.Cell(5).GetValue<DateTime?>();
                            var dateOfBirth = row.Cell(6).GetValue<DateTime?>();
                            var placeOfBirth = row.Cell(7).GetValue<string>();
                            var genderString = row.Cell(8).GetValue<string>();
                            var qualification = row.Cell(9).GetValue<string>();
                            var lastSchool = row.Cell(10).GetValue<string>();
                            var address = row.Cell(11).GetValue<string>();
                            var fatherName = row.Cell(12).GetValue<string>();
                            var fatherCnic = row.Cell(13).GetValue<string>();
                            var fatherPhone = row.Cell(14).GetValue<string>();
                            var fatherProfession = row.Cell(15).GetValue<string>();
                            var fatherWorkAddress = row.Cell(16).GetValue<string>();
                            var tradeBatchName = row.Cell(17).GetValue<string>();
                            var admissionDate = row.Cell(18).GetValue<DateTime?>();
                            var status = row.Cell(19).GetValue<StudentStatus>();

                            // 2. Perform mandatory field validation
                            if (string.IsNullOrWhiteSpace(grNumber)) grNumber = null;
                            if (existingGrNumbers.Contains(grNumber) || studentProfilesToCreate.Any(p => p.GRNumber == grNumber)) throw new Exception($"GR Number '{grNumber}' already exists in the system or in this batch.");
                            if (string.IsNullOrWhiteSpace(name)) throw new Exception("Name is a mandatory field.");
                            if (string.IsNullOrWhiteSpace(phoneNumber)) throw new Exception("Phone Number is a mandatory field.");
                            if (string.IsNullOrWhiteSpace(cnic)) cnic = null;
                            if (nicIssueDate == null) nicIssueDate = null;
                            if (dateOfBirth == null) throw new Exception("Date Of Birth is a mandatory field.");
                            if (string.IsNullOrWhiteSpace(placeOfBirth)) placeOfBirth = null;
                            if (string.IsNullOrWhiteSpace(genderString)) throw new Exception("Gender is a mandatory field.");
                            if (string.IsNullOrWhiteSpace(qualification)) qualification = null;
                            if (string.IsNullOrWhiteSpace(lastSchool)) lastSchool = null;
                            if (string.IsNullOrWhiteSpace(address)) address = null;
                            if (string.IsNullOrWhiteSpace(fatherName)) throw new Exception("Father's Name is a mandatory field.");
                            if (string.IsNullOrWhiteSpace(fatherCnic)) throw new Exception("Father's CNIC is a mandatory field.");
                            if (string.IsNullOrWhiteSpace(fatherPhone)) fatherPhone = null;
                            if (string.IsNullOrWhiteSpace(fatherProfession)) fatherProfession = null;
                            if (string.IsNullOrWhiteSpace(fatherWorkAddress)) fatherWorkAddress = null;
                            if (string.IsNullOrWhiteSpace(tradeBatchName)) throw new Exception("Trade Batch Number is a mandatory field.");
                            if (admissionDate == null) admissionDate = DateTime.UtcNow;

                            // 3. Convert TradeBatchName to TradeBatchId
                            if (!tradeBatchLookup.TryGetValue(tradeBatchName.ToLower(), out var tradeBatchId))
                                throw new Exception($"Trade Batch '{tradeBatchName}' not found in the system.");

                            // 4. Convert Gender string to enum
                            if (!genderLookup.TryGetValue(genderString, out var gender))
                                throw new Exception($"Invalid Gender value: '{genderString}'. Must be 'Male', 'Female', or 'Other'.");

                            // 5. Generate and validate unique user data (check against DB and current batch)
                            var sanitizedName = Regex.Replace(name.ToLower(), @"\s+", ".").Split('.').FirstOrDefault() ?? "student";
                            var randomFiveDigitNumber = new Random().Next(10000, 99999);
                            var tempEmail = $"{sanitizedName}{randomFiveDigitNumber}@mailinator.com";
                            var tempPassword = $"{sanitizedName}@123";

                            if (await _studentUserRepository.IsEmailUniqueAsync(tempEmail) == false || studentUsersToCreate.Any(u => u.Email == tempEmail))
                                throw new Exception($"Generated email '{tempEmail}' already exists in the database or in this batch.");
                            if (await _studentUserRepository.IsPhoneNumberUniqueAsync(phoneNumber) == false || studentUsersToCreate.Any(u => u.PhoneNumber == phoneNumber))
                                throw new Exception($"Phone number '{phoneNumber}' already exists in the database or in this batch.");
                            if (!string.IsNullOrWhiteSpace(cnic) && await _studentProfileRepository.IsCNICUniqueAsync(cnic) == false || studentProfilesToCreate.Any(p => p.CNIC == cnic))
                                throw new Exception($"Student's CNIC '{cnic}' already exists in the database or in this batch.");

                            // 6. Create StudentUser and StudentProfile entities
                            var user = new StudentUser
                            {
                                Email = tempEmail,
                                PhoneNumber = phoneNumber,
                                PasswordHash = PasswordHasher.Hash(tempPassword),
                                IsActive = false,
                                IsPhoneVerified = false
                            };
                            studentUsersToCreate.Add(user);

                            var profile = new StudentProfile
                            {
                                StudentUser = user,
                                Name = name,
                                GRNumber = grNumber,
                                CNIC = cnic,
                                NicIssueDate = nicIssueDate,
                                DateOfBirth = dateOfBirth,
                                PlaceOfBirth = placeOfBirth,
                                Gender = gender,
                                Qualification = qualification,
                                LastSchoolAttended = lastSchool,
                                Address = address,
                                FatherName = fatherName,
                                FatherCNIC = fatherCnic,
                                FatherPhoneNumber = fatherPhone,
                                FatherProfession = fatherProfession,
                                FatherWorkAddress = fatherWorkAddress,
                                EnrollmentDate = admissionDate,
                                Status = status,
                                StudentTrades = new List<StudentTrade>
                                {
                                    new StudentTrade
                                    {
                                        TradeBatchId = tradeBatchId,
                                        EnrollmentDate = admissionDate.Value
                                    }
                                }
                            };
                            studentProfilesToCreate.Add(profile);
                        }
                        catch (Exception ex)
                        {
                            response.FailedImports++;
                            response.FailedRecords.Add(new FailedRecordDto { RowNumber = i, ErrorMessage = ex.Message, RecordData = recordData });
                        }
                    }
                }
            }

            // Process all collected records in a single transaction
            if (studentUsersToCreate.Any())
            {
                using (var transaction = await _context.Database.BeginTransactionAsync())
                {
                    try
                    {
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

        public async Task<ApiResponse<List<StudentEnrollmentListDto>>> GetMyEnrollmentsForFeedbackAsync()
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdClaim, out var studentUserId))
            {
                return new ApiResponse<List<StudentEnrollmentListDto>> { Success = false, Message = "Invalid user token.", StatusCode = (int)HttpStatusCode.Unauthorized };
            }

            var studentProfile = (await _studentProfileRepository.FindAsync(p => p.StudentUserId == studentUserId)).FirstOrDefault();
            if (studentProfile == null)
            {
                return new ApiResponse<List<StudentEnrollmentListDto>> { Success = false, Message = ErrorMessages.STUDENT_NOT_FOUND, StatusCode = (int)HttpStatusCode.NotFound };
            }

            // 1. Get a list of all enrollment IDs that this student has already submitted feedback for.
            var feedbackSubmittedIds = await _context.StudentFeedbacks
                .Where(f => f.StudentTrade.StudentProfileId == studentProfile.Id)
                .Select(f => f.StudentTradeId)
                .Distinct()
                .ToListAsync();

            // 2. Get all enrollments for this student where the ID is NOT in the list of submitted IDs.
            var enrollments = await _context.StudentTrades
                .Include(st => st.TradeBatch.ExaminationBoardTrade.Trade)
                .Include(st => st.TradeBatch.ExaminationBoardTrade.ExaminationBoard)
                .Where(st => st.StudentProfileId == studentProfile.Id && !feedbackSubmittedIds.Contains(st.Id))
                .Select(st => new StudentEnrollmentListDto
                {
                    StudentTradeId = st.Id,
                    DisplayName = $"{st.TradeBatch.ExaminationBoardTrade.Trade.Name} ({st.TradeBatch.BatchNumber})"
                })
                .ToListAsync();

            return new ApiResponse<List<StudentEnrollmentListDto>> { Success = true, Data = enrollments, StatusCode = (int)HttpStatusCode.OK };
        }

        public async Task<ApiResponse<StudentTradeDto>> EnrollStudentAsync(int studentProfileId, EnrollStudentDto request)
        {
            var studentProfile = await _studentProfileRepository.GetByIdAsync(studentProfileId);
            if (studentProfile == null)
                return new ApiResponse<StudentTradeDto> { Success = false, Message = ErrorMessages.STUDENT_NOT_FOUND, StatusCode = (int)HttpStatusCode.NotFound };

            var tradeBatch = await _context.TradeBatches.FindAsync(request.TradeBatchId);
            if (tradeBatch == null)
                return new ApiResponse<StudentTradeDto> { Success = false, Message = ErrorMessages.BATCH_NOT_FOUND, StatusCode = (int)HttpStatusCode.NotFound };

            if (tradeBatch.CurrentStudents >= tradeBatch.MaxStudents)
                return new ApiResponse<StudentTradeDto> { Success = false, Message = $"Batch '{tradeBatch.BatchNumber}' is full.", StatusCode = (int)HttpStatusCode.BadRequest };

            var alreadyEnrolled = await _context.StudentTrades.AnyAsync(st => st.StudentProfileId == studentProfileId && st.TradeBatchId == request.TradeBatchId);
            if (alreadyEnrolled)
                return new ApiResponse<StudentTradeDto> { Success = false, Message = "Student is already enrolled in this batch.", StatusCode = (int)HttpStatusCode.BadRequest };

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var enrollment = new StudentTrade
                {
                    StudentProfileId = studentProfileId,
                    TradeBatchId = request.TradeBatchId,
                    EnrollmentDate = DateTime.UtcNow,
                    IsActive = true
                };
                _context.StudentTrades.Add(enrollment);

                tradeBatch.CurrentStudents = (tradeBatch.CurrentStudents ?? 0) + 1;
                _context.TradeBatches.Update(tradeBatch);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                // You would need a MapToDto method for StudentTradeDto here
                return new ApiResponse<StudentTradeDto> { Success = true, Message = "Student enrolled successfully.", StatusCode = (int)HttpStatusCode.Created };
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return new ApiResponse<StudentTradeDto> { Success = false, Message = $"An error occurred: {ex.Message}", StatusCode = (int)HttpStatusCode.InternalServerError };
            }
        }

        public async Task<ApiResponse> CancelEnrollmentAsync(int enrollmentId)
        {
            var enrollment = await _context.StudentTrades.Include(st => st.TradeBatch).FirstOrDefaultAsync(st => st.Id == enrollmentId);
            if (enrollment == null)
                return new ApiResponse { Success = false, Message = "Enrollment record not found.", StatusCode = (int)HttpStatusCode.NotFound };

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Decrease the student count in the batch
                if (enrollment.TradeBatch.CurrentStudents > 0)
                {
                    enrollment.TradeBatch.CurrentStudents--;
                }

                // Remove the enrollment record
                _context.StudentTrades.Remove(enrollment);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return new ApiResponse { Success = true, Message = "Enrollment cancelled successfully.", StatusCode = (int)HttpStatusCode.OK };
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return new ApiResponse { Success = false, Message = $"An error occurred: {ex.Message}", StatusCode = (int)HttpStatusCode.InternalServerError };
            }
        }

        #region Helper Methods
        private async Task<string> SaveFileAsync(IFormFile file, string subfolder)
        {
            string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", subfolder);
            if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

            string uniqueFileName = $"{Guid.NewGuid()}_{file.FileName}";
            string filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }
            return $"/uploads/{subfolder}/{uniqueFileName}";
        }

        // --- NEW: Helper method to delete files ---
        private void DeleteFile(string? filePath)
        {
            if (string.IsNullOrEmpty(filePath)) return;
            var physicalPath = Path.Combine(_webHostEnvironment.WebRootPath, filePath.TrimStart('/'));
            if (File.Exists(physicalPath))
            {
                File.Delete(physicalPath);
            }
        }

        private StudentDto MapStudentToDto(StudentProfile profile)
        {
            return new StudentDto
            {
                Id = profile.Id,
                Name = profile.Name,
                GRNumber = profile.GRNumber,
                CNIC = profile.CNIC,
                NicIssueDate = profile.NicIssueDate,
                DateOfBirth = profile.DateOfBirth,
                PlaceOfBirth = profile.PlaceOfBirth,
                Gender = profile.Gender,
                Qualification = profile.Qualification,
                LastSchoolAttended = profile.LastSchoolAttended,
                FatherName = profile.FatherName,
                FatherCNIC = profile.FatherCNIC,
                FatherPhoneNumber = profile.FatherPhoneNumber,
                FatherProfession = profile.FatherProfession,
                FatherWorkAddress = profile.FatherWorkAddress,
                Address = profile.Address,
                EnrollmentDate = profile.EnrollmentDate,
                IsFeePaid = profile.IsFeePaid,
                Status = profile.Status,
                Documents = profile.Documents?.Select(d => new StudentDocumentDto
                {
                    Id = d.Id,
                    DocumentType = d.DocumentType,
                    FilePath = d.FilePath
                }).ToList() ?? new List<StudentDocumentDto>(),
                Enrollments = profile.StudentTrades?.Select(st => new StudentTradeDto
                {
                    EnrollmentId = st.Id,
                    TradeName = st.TradeBatch.ExaminationBoardTrade.Trade.Name,
                    BoardName = st.TradeBatch.ExaminationBoardTrade.ExaminationBoard.Name,
                    BatchNumber = st.TradeBatch.BatchNumber,
                    Session = st.TradeBatch.Session,
                    EnrollmentDate = st.EnrollmentDate,
                    IsActive = st.IsActive
                }).ToList() ?? new List<StudentTradeDto>(),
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
