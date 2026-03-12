using StudentManagement.DTOs;
using StudentManagement.Models;

namespace StudentManagement.Services.Interfaces
{
    public interface IStudentService
    {
        Task<ApiResponse<PagedResult<StudentResponseDto>>> GetAllAsync(int page, int pageSize, string? search, bool? isActive, string? department);
        Task<ApiResponse<StudentResponseDto>> GetByIdAsync(int id);
        Task<ApiResponse<StudentResponseDto>> CreateAsync(StudentCreateDto dto);
        Task<ApiResponse<StudentResponseDto>> UpdateAsync(int id, StudentUpdateDto dto);
        Task<ApiResponse<bool>> DeleteAsync(int id);
        Task<ApiResponse<StudentResponseDto>> GetByUsernameAsync(string username);
    }

    public interface IAttendanceService
    {
        Task<ApiResponse<List<AttendanceResponseDto>>> GetByStudentAsync(int studentId);
        Task<ApiResponse<bool>> MarkBulkAsync(BulkAttendanceDto dto);
        Task<ApiResponse<List<StudentAttendanceItem>>> GetAttendanceSheetAsync(string department, DateTime date);
        Task<ApiResponse<object>> GetAttendanceSummaryAsync(int studentId);
    }

    public interface IFeeService
    {
        Task<ApiResponse<List<FeeResponseDto>>> GetByStudentAsync(int studentId);
        Task<ApiResponse<FeeResponseDto>> CreateAsync(FeeCreateDto dto);
        Task<ApiResponse<FeeResponseDto>> UpdatePaymentAsync(int id, FeeUpdateDto dto);
        Task<ApiResponse<bool>> DeleteAsync(int id);
        Task<ApiResponse<object>> GetFeeSummaryAsync(int studentId);
    }

    public interface IAuthService
    {
        Task<ApiResponse<AuthResponseDto>> RegisterAsync(RegisterDto dto);
        Task<ApiResponse<AuthResponseDto>> LoginAsync(LoginDto dto);
        Task<ApiResponse<AuthResponseDto>> StudentLoginAsync(StudentLoginDto dto);
        Task<ApiResponse<bool>> ForgotPasswordAsync(string email, string baseUrl); // ✅
        Task<ApiResponse<bool>> ResetPasswordAsync(ResetPasswordDto dto);           // ✅
        Task<ApiResponse<bool>> SendOtpAsync(string phoneNumber);
        Task<ApiResponse<bool>> VerifyOtpAndResetAsync(VerifyOtpDto dto);
        string GenerateToken(User user);
        string GenerateStudentToken(Student student);
    }
}