using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using StudentManagement.Data;
using StudentManagement.DTOs;
using StudentManagement.Models;
using StudentManagement.Repositories.Interfaces;
using StudentManagement.Services.Interfaces;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace StudentManagement.Services
{
    public class AuthService(
        IUserRepository userRepo,
        IConfiguration config,
        AppDbContext context,
        SmsService smsService) : IAuthService
    {
        public async Task<ApiResponse<AuthResponseDto>> RegisterAsync(RegisterDto dto)
        {
            if (await userRepo.UsernameExistsAsync(dto.Username))
                return ApiResponse<AuthResponseDto>.FailResponse("Username already taken.");

            var user = new User
            {
                Username = dto.Username,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                Role = dto.Role,
                CreatedAt = DateTime.UtcNow
            };

            await userRepo.CreateAsync(user);
            var token = GenerateToken(user);
            var exp = DateTime.UtcNow.AddMinutes(
                Convert.ToDouble(config["Jwt:ExpirationMinutes"]));

            return ApiResponse<AuthResponseDto>.SuccessResponse(new AuthResponseDto
            {
                Token = token,
                Username = user.Username,
                Role = user.Role,
                Expiration = exp
            }, "Registered successfully.", 201);
        }

        public async Task<ApiResponse<AuthResponseDto>> LoginAsync(LoginDto dto)
        {
            var user = await userRepo.GetByUsernameAsync(dto.Username);
            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                return ApiResponse<AuthResponseDto>.FailResponse(
                    "Invalid username or password.", 401);

            var token = GenerateToken(user);
            var exp = DateTime.UtcNow.AddMinutes(
                Convert.ToDouble(config["Jwt:ExpirationMinutes"]));

            return ApiResponse<AuthResponseDto>.SuccessResponse(new AuthResponseDto
            {
                Token = token,
                Username = user.Username,
                Role = user.Role,
                Expiration = exp
            }, "Login successful.");
        }

        public async Task<ApiResponse<AuthResponseDto>> StudentLoginAsync(StudentLoginDto dto)
        {
            var username = dto.Username?.Trim();
            var password = dto.Password?.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                return ApiResponse<AuthResponseDto>.FailResponse(
                    "Username and password are required.", 401);

            // ✅ Case-insensitive username search
            var student = await context.Students
                .FirstOrDefaultAsync(s => s.Username != null &&
                    s.Username.ToLower() == username.ToLower());

            if (student == null)
                return ApiResponse<AuthResponseDto>.FailResponse(
                    "No student found with this username.", 401);

            if (string.IsNullOrEmpty(student.PasswordHash))
                return ApiResponse<AuthResponseDto>.FailResponse(
                    "Password not set. Please contact admin.", 401);

            if (!student.IsActive)
                return ApiResponse<AuthResponseDto>.FailResponse(
                    "Your account is inactive. Please contact admin.", 401);

            bool passwordValid = false;
            try
            {
                passwordValid = BCrypt.Net.BCrypt.Verify(password, student.PasswordHash);
            }
            catch
            {
                return ApiResponse<AuthResponseDto>.FailResponse(
                    "Password error. Please contact admin.", 401);
            }

            if (!passwordValid)
                return ApiResponse<AuthResponseDto>.FailResponse(
                    "Incorrect password.", 401);

            var token = GenerateStudentToken(student);
            var exp = DateTime.UtcNow.AddMinutes(
                Convert.ToDouble(config["Jwt:ExpirationMinutes"]));

            return ApiResponse<AuthResponseDto>.SuccessResponse(new AuthResponseDto
            {
                Token = token,
                Username = student.Username ?? string.Empty,
                Role = "Student",
                Expiration = exp
            }, "Login successful.");
        }

        public async Task<ApiResponse<bool>> ForgotPasswordAsync(string email, string baseUrl)
        {
            var user = await userRepo.GetByEmailAsync(email);
            if (user == null)
                return ApiResponse<bool>.FailResponse(
                    "No account found with this email.", 404);

            var token = Guid.NewGuid().ToString("N");

            var resetRecord = new PasswordReset
            {
                Email = email,
                Token = token,
                ExpiresAt = DateTime.UtcNow.AddHours(1),
                IsUsed = false,
                CreatedAt = DateTime.UtcNow
            };

            context.PasswordResets.Add(resetRecord);
            await context.SaveChangesAsync();

            var resetLink = $"{baseUrl}/Auth/ResetPassword?token={token}&email={email}";

            // Uncomment when email service is configured:
            // await emailService.SendPasswordResetEmailAsync(email, resetLink);

            return ApiResponse<bool>.SuccessResponse(true,
                $"Reset link: {resetLink}");
        }

        public async Task<ApiResponse<bool>> ResetPasswordAsync(ResetPasswordDto dto)
        {
            var resetRecord = context.PasswordResets
                .FirstOrDefault(r =>
                    r.Token == dto.Token &&
                    r.Email == dto.Email &&
                    !r.IsUsed &&
                    r.ExpiresAt > DateTime.UtcNow);

            if (resetRecord == null)
                return ApiResponse<bool>.FailResponse(
                    "Invalid or expired reset link. Please request a new one.", 400);

            var user = await userRepo.GetByEmailAsync(dto.Email);
            if (user == null)
                return ApiResponse<bool>.FailResponse("User not found.", 404);

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
            resetRecord.IsUsed = true;

            await context.SaveChangesAsync();

            return ApiResponse<bool>.SuccessResponse(true, "Password reset successfully!");
        }

        public async Task<ApiResponse<bool>> SendOtpAsync(string phoneNumber)
        {
            var student = await context.Students
                .FirstOrDefaultAsync(s => s.PhoneNumber == phoneNumber);

            if (student == null)
                return ApiResponse<bool>.FailResponse(
                    "No account found with this mobile number.", 404);

            var otp = new Random().Next(100000, 999999).ToString();

            var otpRecord = new OtpRecord
            {
                PhoneNumber = phoneNumber,
                Otp = otp,
                ExpiresAt = DateTime.UtcNow.AddMinutes(10),
                IsUsed = false,
                CreatedAt = DateTime.UtcNow
            };

            context.OtpRecords.Add(otpRecord);
            await context.SaveChangesAsync();

            // ⚠️ Twilio disabled - India numbers need paid account
            // await smsService.SendOtpAsync(phoneNumber, otp);

            // ✅ Return OTP in message for testing
            return ApiResponse<bool>.SuccessResponse(true, otp);
        }

        public async Task<ApiResponse<bool>> VerifyOtpAndResetAsync(VerifyOtpDto dto)
        {
            var otpRecord = await context.OtpRecords
                .Where(o => o.PhoneNumber == dto.PhoneNumber &&
                            o.Otp == dto.Otp &&
                            !o.IsUsed &&
                            o.ExpiresAt > DateTime.UtcNow)
                .OrderByDescending(o => o.CreatedAt)
                .FirstOrDefaultAsync();

            if (otpRecord == null)
                return ApiResponse<bool>.FailResponse(
                    "Invalid or expired OTP.", 400);

            var student = await context.Students
                .FirstOrDefaultAsync(s => s.PhoneNumber == dto.PhoneNumber);

            if (student == null)
                return ApiResponse<bool>.FailResponse("Student not found.", 404);

            student.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
            otpRecord.IsUsed = true;

            await context.SaveChangesAsync();

            return ApiResponse<bool>.SuccessResponse(true, "Password reset successfully!");
        }

        public string GenerateToken(User user)
        {
            ArgumentNullException.ThrowIfNull(user);
            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(config["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var token = new JwtSecurityToken(
                issuer: config["Jwt:Issuer"],
                audience: config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(
                    Convert.ToDouble(config["Jwt:ExpirationMinutes"])),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public string GenerateStudentToken(Student student)
        {
            ArgumentNullException.ThrowIfNull(student);
            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(config["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, student.Id.ToString()),
                new Claim(ClaimTypes.Name, student.Username ?? string.Empty),
                new Claim(ClaimTypes.Role, "Student"),
                new Claim("StudentId", student.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var token = new JwtSecurityToken(
                issuer: config["Jwt:Issuer"],
                audience: config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(
                    Convert.ToDouble(config["Jwt:ExpirationMinutes"])),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}