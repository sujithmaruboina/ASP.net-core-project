using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentManagement.DTOs;
using StudentManagement.Services.Interfaces;
using System.Security.Claims;

namespace StudentManagement.Controllers
{
    public class StudentPortalController(
        IAuthService authService,
        IStudentService studentService,
        IAttendanceService attendanceService,
        IFeeService feeService) : Controller
    {
        public IActionResult Login() => View(new StudentLoginDto());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(StudentLoginDto dto)
        {
            if (!ModelState.IsValid) return View(dto);

            var result = await authService.StudentLoginAsync(dto);
            if (!result.Success)
            {
                ModelState.AddModelError("", result.Message);
                return View(dto);
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, result.Data!.Username),
                new Claim(ClaimTypes.Role, "Student"),
                new Claim("JwtToken", result.Data.Token)
            };

            var identity = new ClaimsIdentity(claims,
                CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme, principal,
                new AuthenticationProperties
                {
                    IsPersistent = true,
                    ExpiresUtc = result.Data.Expiration
                });

            return RedirectToAction(nameof(Dashboard));
        }

        [Authorize(Roles = "Student")]
        public async Task<IActionResult> Dashboard()
        {
            var username = User.Identity?.Name;
            var studentResult = await studentService.GetByUsernameAsync(username!);
            if (!studentResult.Success) return RedirectToAction(nameof(Login));

            var student = studentResult.Data!;
            var attendance = await attendanceService.GetAttendanceSummaryAsync(student.Id);
            var fees = await feeService.GetFeeSummaryAsync(student.Id);

            ViewBag.Student = student;
            ViewBag.Attendance = attendance.Data;
            ViewBag.Fees = fees.Data;
            return View();
        }

        [Authorize(Roles = "Student")]
        public async Task<IActionResult> Profile()
        {
            var username = User.Identity?.Name;
            var result = await studentService.GetByUsernameAsync(username!);
            if (!result.Success) return RedirectToAction(nameof(Login));
            return View(result.Data);
        }

        [Authorize(Roles = "Student")]
        public async Task<IActionResult> Attendance()
        {
            var username = User.Identity?.Name;
            var studentResult = await studentService.GetByUsernameAsync(username!);
            if (!studentResult.Success) return RedirectToAction(nameof(Login));

            var student = studentResult.Data!;
            var attendance = await attendanceService.GetByStudentAsync(student.Id);
            var summary = await attendanceService.GetAttendanceSummaryAsync(student.Id);

            ViewBag.Student = student;
            ViewBag.Summary = summary.Data;
            return View(attendance.Data);
        }

        [Authorize(Roles = "Student")]
        public async Task<IActionResult> Fees()
        {
            var username = User.Identity?.Name;
            var studentResult = await studentService.GetByUsernameAsync(username!);
            if (!studentResult.Success) return RedirectToAction(nameof(Login));

            var student = studentResult.Data!;
            var fees = await feeService.GetByStudentAsync(student.Id);
            var summary = await feeService.GetFeeSummaryAsync(student.Id);

            ViewBag.Student = student;
            ViewBag.Summary = summary.Data;
            return View(fees.Data);
        }

        public IActionResult ForgotPassword()
            => View(new ForgotPasswordByPhoneDto());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordByPhoneDto dto)
        {
            if (!ModelState.IsValid) return View(dto);

            var result = await authService.SendOtpAsync(dto.PhoneNumber);
            if (!result.Success)
            {
                ModelState.AddModelError("", result.Message);
                return View(dto);
            }

            TempData["Phone"] = dto.PhoneNumber;
            TempData["Success"] = $"Your OTP is: {result.Message}"; // ✅ Shows OTP
            return RedirectToAction(nameof(VerifyOtp));
        }

        public IActionResult VerifyOtp()
        {
            var phone = TempData.Peek("Phone") as string;
            var success = TempData["Success"] as string;
            ViewBag.OtpMessage = success;
            return View(new VerifyOtpDto { PhoneNumber = phone ?? string.Empty });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> VerifyOtp(VerifyOtpDto dto)
        {
            if (!ModelState.IsValid) return View(dto);

            var result = await authService.VerifyOtpAndResetAsync(dto);
            if (!result.Success)
            {
                ModelState.AddModelError("", result.Message);
                return View(dto);
            }

            TempData["Success"] = "Password reset successfully! Please login.";
            return RedirectToAction(nameof(Login));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction(nameof(Login));
        }
    }
}