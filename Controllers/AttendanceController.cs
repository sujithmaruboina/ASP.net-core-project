using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentManagement.DTOs;
using StudentManagement.Services.Interfaces;

namespace StudentManagement.Controllers
{
    [Authorize]
    public class AttendanceController(
        IAttendanceService attendanceService,
        IStudentService studentService) : Controller
    {
        // GET: /Attendance/Mark?department=CSE
        public async Task<IActionResult> Mark(string department = "CSE",
            DateTime? date = null)
        {
            date ??= DateTime.Today;
            var sheet = await attendanceService
                .GetAttendanceSheetAsync(department, date.Value);

            var dto = new BulkAttendanceDto
            {
                Date = date.Value,
                Department = department,
                Students = sheet.Data ?? new()
            };

            ViewBag.Departments = new[]
                { "CSE", "IT", "ECE", "EEE", "CSM", "CSD", "MEC" };
            return View(dto);
        }

        // POST: /Attendance/Mark
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Mark(BulkAttendanceDto dto)
        {
            await attendanceService.MarkBulkAsync(dto);
            TempData["Success"] = "Attendance marked successfully!";
            return RedirectToAction(nameof(Mark),
                new { department = dto.Department, date = dto.Date.ToString("yyyy-MM-dd") });
        }

        // GET: /Attendance/Student/5
        public async Task<IActionResult> Student(int id)
        {
            var student = await studentService.GetByIdAsync(id);
            if (!student.Success) return NotFound();

            var attendance = await attendanceService.GetByStudentAsync(id);
            var summary = await attendanceService.GetAttendanceSummaryAsync(id);

            ViewBag.Student = student.Data;
            ViewBag.Summary = summary.Data;
            return View(attendance.Data);
        }
    }
}