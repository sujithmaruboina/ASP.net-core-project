using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentManagement.DTOs;
using StudentManagement.Models;
using StudentManagement.Repositories.Interfaces;
using StudentManagement.Services.Interfaces;
using System.Security.Claims;

namespace StudentManagement.Controllers
{
    public class AuthController(
        IAuthService authService,
        IUserRepository userRepo) : Controller
    {
        // GET: /Auth/Login
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");
            ViewBag.ReturnUrl = returnUrl;
            return View(new LoginDto());
        }

        // POST: /Auth/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginDto dto, string? returnUrl = null)
        {
            if (!ModelState.IsValid) return View(dto);

            var result = await authService.LoginAsync(dto);
            if (!result.Success)
            {
                ModelState.AddModelError("", result.Message);
                return View(dto);
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, result.Data!.Username),
                new Claim(ClaimTypes.Role, result.Data.Role),
                new Claim("JwtToken", result.Data.Token)
            };

            var identity = new ClaimsIdentity(claims,
                CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                new AuthenticationProperties
                {
                    IsPersistent = true,
                    ExpiresUtc = result.Data.Expiration
                });

            TempData["Success"] = $"Welcome, {result.Data.Username}!";

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "Home");
        }

        // GET: /Auth/Register - Admin only
        [Authorize(Roles = "Admin")]
        public IActionResult Register() => View(new RegisterDto());

        // POST: /Auth/Register - Admin only
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            if (!ModelState.IsValid) return View(dto);

            var result = await authService.RegisterAsync(dto);
            if (!result.Success)
            {
                ModelState.AddModelError("", result.Message);
                return View(dto);
            }

            TempData["Success"] = $"Account created for {dto.Username}!";
            return RedirectToAction(nameof(UserList));
        }

        // GET: /Auth/UserList - Admin only
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UserList()
        {
            var users = await userRepo.GetAllAsync();
            return View(users);
        }

        // POST: /Auth/DeleteUser - Admin only
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteUser(int id)
        {
            await userRepo.DeleteAsync(id);
            TempData["Success"] = "User deleted successfully.";
            return RedirectToAction(nameof(UserList));
        }

        // GET: /Auth/ForgotPassword
        public IActionResult ForgotPassword() => View(new ForgotPasswordDto());

        // POST: /Auth/ForgotPassword
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordDto dto)
        {
            if (!ModelState.IsValid) return View(dto);

            var baseUrl = $"{Request.Scheme}://{Request.Host}";
            var result = await authService.ForgotPasswordAsync(dto.Email, baseUrl);

            if (!result.Success)
            {
                ModelState.AddModelError("", result.Message);
                return View(dto);
            }

            TempData["Success"] = "Password reset link generated! " + result.Message;
            return View(dto);
        }

        // GET: /Auth/ResetPassword
        public IActionResult ResetPassword(string token, string email)
            => View(new ResetPasswordDto { Token = token, Email = email });

        // POST: /Auth/ResetPassword
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordDto dto)
        {
            if (!ModelState.IsValid) return View(dto);

            var result = await authService.ResetPasswordAsync(dto);
            if (!result.Success)
            {
                ModelState.AddModelError("", result.Message);
                return View(dto);
            }

            TempData["Success"] = "Password reset successfully! Please log in.";
            return RedirectToAction(nameof(Login));
        }

        // POST: /Auth/Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction(nameof(Login));
        }

        // GET: /Auth/AccessDenied
        public IActionResult AccessDenied() => View();
    }
}