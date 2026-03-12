using Microsoft.EntityFrameworkCore;
using StudentManagement.Data;
using StudentManagement.DTOs;
using StudentManagement.Models;
using StudentManagement.Services.Interfaces;

namespace StudentManagement.Services
{
    public class AttendanceService(AppDbContext context) : IAttendanceService
    {
        public async Task<ApiResponse<List<AttendanceResponseDto>>> GetByStudentAsync(int studentId)
        {
            var attendances = await context.Attendances
                .Include(a => a.Student)
                .Where(a => a.StudentId == studentId)
                .OrderByDescending(a => a.Date)
                .Select(a => new AttendanceResponseDto
                {
                    Id = a.Id,
                    StudentId = a.StudentId,
                    StudentName = a.Student.FullName,
                    RollNumber = a.Student.RollNumber,
                    Date = a.Date,
                    Status = a.Status,
                    Remarks = a.Remarks
                })
                .ToListAsync();

            return ApiResponse<List<AttendanceResponseDto>>.SuccessResponse(attendances);
        }

        public async Task<ApiResponse<List<StudentAttendanceItem>>> GetAttendanceSheetAsync(
            string department, DateTime date)
        {
            var students = await context.Students
                .Where(s => s.Department == department && s.IsActive)
                .OrderBy(s => s.RollNumber)
                .ToListAsync();

            var existingAttendances = await context.Attendances
                .Where(a => a.Date.Date == date.Date &&
                            a.Student.Department == department)
                .ToListAsync();

            var sheet = students.Select(s =>
            {
                var att = existingAttendances.FirstOrDefault(a => a.StudentId == s.Id);
                return new StudentAttendanceItem
                {
                    StudentId = s.Id,
                    StudentName = s.FullName,
                    RollNumber = s.RollNumber,
                    Status = att?.Status ?? "Present",
                    Remarks = att?.Remarks
                };
            }).ToList();

            return ApiResponse<List<StudentAttendanceItem>>.SuccessResponse(sheet);
        }

        public async Task<ApiResponse<bool>> MarkBulkAsync(BulkAttendanceDto dto)
        {
            // Remove existing attendance for that date and department
            var existing = await context.Attendances
                .Where(a => a.Date.Date == dto.Date.Date &&
                            a.Student.Department == dto.Department)
                .ToListAsync();

            context.Attendances.RemoveRange(existing);

            // Add new attendance records
            var records = dto.Students.Select(s => new Attendance
            {
                StudentId = s.StudentId,
                Date = dto.Date.Date,
                Status = s.Status,
                Remarks = s.Remarks,
                CreatedAt = DateTime.UtcNow
            });

            await context.Attendances.AddRangeAsync(records);
            await context.SaveChangesAsync();

            return ApiResponse<bool>.SuccessResponse(true, "Attendance marked successfully.");
        }

        public async Task<ApiResponse<object>> GetAttendanceSummaryAsync(int studentId)
        {
            var total = await context.Attendances
                .CountAsync(a => a.StudentId == studentId);

            var present = await context.Attendances
                .CountAsync(a => a.StudentId == studentId && a.Status == "Present");

            var absent = await context.Attendances
                .CountAsync(a => a.StudentId == studentId && a.Status == "Absent");

            var late = await context.Attendances
                .CountAsync(a => a.StudentId == studentId && a.Status == "Late");

            var percentage = total > 0
                ? Math.Round((double)present / total * 100, 2)
                : 0;

            return ApiResponse<object>.SuccessResponse(new
            {
                Total = total,
                Present = present,
                Absent = absent,
                Late = late,
                Percentage = percentage
            });
        }
    }
}
