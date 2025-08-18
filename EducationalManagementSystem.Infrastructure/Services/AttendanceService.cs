using EducationalManagementSystem.Application.IRepositories;
using EducationalManagementSystem.Application.Services;
using EducationalManagementSystem.Domain.Entities;
using EducationalManagementSystem.Domain.Enums;
using EducationalManagementSystem.Shared.DTOs.Attendance;
using EducationalManagementSystem.Shared.Models;
using System.Net;

namespace EducationalManagementSystem.Infrastructure.Services
{
    public class AttendanceService : IAttendanceService
    {
        private readonly IAttendanceRecordRepository _attendanceRepository;
        private readonly IStudentProfileRepository _studentProfileRepository;

        public AttendanceService(IAttendanceRecordRepository attendanceRepository,IStudentProfileRepository studentProfileRepository)
        {
            _attendanceRepository = attendanceRepository;
            _studentProfileRepository = studentProfileRepository;
        }

        public async Task<ApiResponse<List<AttendanceSheetStudentDto>>> GetAttendanceSheetAsync(int tradeBatchId, DateOnly date)
        {
            // 1. Get all ACTIVE students for the batch
            var activeStudents = await _studentProfileRepository.FindAsync(
                s => s.StudentTrades.Any(st => st.TradeBatchId == tradeBatchId) && s.Status == StudentStatus.Active
            );

            // 2. Get existing attendance records for that day
            var existingRecords = await _attendanceRepository.GetAttendanceForBatchOnDateAsync(tradeBatchId, date);

            // 3. Map students to DTOs, including their marked status for the day
            var attendanceSheet = activeStudents.Select(student => new AttendanceSheetStudentDto
            {
                StudentProfileId = student.Id,
                StudentName = student.Name,
                GRNumber = student.GRNumber,
                Status = existingRecords.FirstOrDefault(r => r.StudentProfileId == student.Id)?.Status
            }).ToList();

            return new ApiResponse<List<AttendanceSheetStudentDto>> { Success = true, Data = attendanceSheet };
        }

        public async Task<ApiResponse> MarkAttendanceAsync(MarkAttendanceDto request)
        {
            // Note: Add logic here to get the current faculty user's ID from HttpContext
            var facultyId = 1; // Placeholder for the logged-in faculty's ID

            // Find if a record already exists for this student on this day
            var existingRecord = (await _attendanceRepository.FindAsync(
                ar => ar.StudentProfileId == request.StudentProfileId && ar.Date == request.Date
            )).FirstOrDefault();

            if (existingRecord != null)
            {
                // Update existing record
                existingRecord.Status = request.Status;
                existingRecord.Remarks = request.Remarks;
                existingRecord.MarkedByFacultyId = facultyId;
                await _attendanceRepository.UpdateAsync(existingRecord);
            }
            else
            {
                // Create new record
                var newRecord = new AttendanceRecord
                {
                    StudentProfileId = request.StudentProfileId,
                    TradeBatchId = request.TradeBatchId,
                    Date = request.Date,
                    Status = request.Status,
                    Remarks = request.Remarks,
                    MarkedByFacultyId = facultyId
                };
                await _attendanceRepository.AddAsync(newRecord);
            }

            return new ApiResponse { Success = true, Message = "Attendance marked successfully." };
        }

        // Add this new method to your service implementation
        public async Task<ApiResponse<PaginatedResult<AdminAttendanceRecordDto>>> GetAdminAttendanceReportAsync(AttendanceReportFilter filter)
        {
            var result = await _attendanceRepository.GetPaginatedAdminReportAsync(filter);
            var dtos = result.Data.Select(ar => new AdminAttendanceRecordDto
            {
                Id = ar.Id,
                StudentName = ar.StudentProfile.Name,
                GRNumber = ar.StudentProfile.GRNumber,
                Date = ar.Date.ToDateTime(TimeOnly.MinValue),
                TradeName = ar.TradeBatch.ExaminationBoardTrade.Trade.Name,
                BatchNumber = ar.TradeBatch.BatchNumber,
                Status = ar.Status.ToString(),
                MarkedByFaculty = ar.MarkedByFaculty.User.Name
            }).ToList();

            var paginatedResultDto = new PaginatedResult<AdminAttendanceRecordDto>
            {
                Data = dtos,
                TotalRecords = result.TotalRecords
            };

            var paginationInfo = new PaginationInfo
            {
                TotalRecords = result.TotalRecords,
                PageNumber = filter.PageNumber,
                PageSize = filter.PageSize,
                TotalPages = (int)Math.Ceiling(result.TotalRecords / (double)filter.PageSize),
                HasPreviousPage = filter.PageNumber > 1,
                HasNextPage = filter.PageNumber < (int)Math.Ceiling(result.TotalRecords / (double)filter.PageSize)
            };

            return new ApiResponse<PaginatedResult<AdminAttendanceRecordDto>>
            {
                Success = true,
                Data = paginatedResultDto,
                Pagination = paginationInfo,
                StatusCode = (int)HttpStatusCode.OK
            };
        }
    }
}
