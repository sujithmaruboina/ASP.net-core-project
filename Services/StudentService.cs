using StudentManagement.DTOs;
using StudentManagement.Helpers;
using StudentManagement.Models;
using StudentManagement.Repositories.Interfaces;
using StudentManagement.Services.Interfaces;

namespace StudentManagement.Services
{
    public class StudentService(
        IStudentRepository repo,
        IWebHostEnvironment env) : IStudentService
    {
        public async Task<ApiResponse<PagedResult<StudentResponseDto>>> GetAllAsync(
            int page, int pageSize, string? search, bool? isActive, string? department)
        {
            if (page < 1) page = 1;
            if (pageSize < 1 || pageSize > 100) pageSize = 10;

            var students = await repo.GetAllAsync(page, pageSize, search, isActive, department);
            var total = await repo.GetTotalCountAsync(search, isActive, department);

            var result = new PagedResult<StudentResponseDto>
            {
                Items = students.Select(Map),
                TotalCount = total,
                Page = page,
                PageSize = pageSize,
                Search = search
            };

            return ApiResponse<PagedResult<StudentResponseDto>>.SuccessResponse(result);
        }

        public async Task<ApiResponse<StudentResponseDto>> GetByIdAsync(int id)
        {
            var student = await repo.GetByIdAsync(id);
            if (student == null)
                return ApiResponse<StudentResponseDto>.FailResponse(
                    $"Student with ID {id} not found.", 404);

            return ApiResponse<StudentResponseDto>.SuccessResponse(Map(student));
        }

        public async Task<ApiResponse<StudentResponseDto>> GetByUsernameAsync(string username)
        {
            var student = await repo.GetByUsernameAsync(username);
            if (student == null)
                return ApiResponse<StudentResponseDto>.FailResponse("Student not found.", 404);

            return ApiResponse<StudentResponseDto>.SuccessResponse(Map(student));
        }

        public async Task<ApiResponse<StudentResponseDto>> CreateAsync(StudentCreateDto dto)
        {
            var existing = await repo.GetByEmailAsync(dto.Email);
            if (existing != null)
                return ApiResponse<StudentResponseDto>.FailResponse(
                    "A student with this email already exists.");

            // Save photo if provided
            string? photoPath = null;
            if (dto.Photo != null)
            {
                try
                {
                    photoPath = await PhotoHelper.SavePhotoAsync(dto.Photo, env);
                }
                catch (InvalidOperationException ex)
                {
                    return ApiResponse<StudentResponseDto>.FailResponse(ex.Message);
                }
            }

            var student = new Student
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                DateOfBirth = dto.DateOfBirth,
                Department = dto.Department,
                EnrollmentYear = dto.EnrollmentYear,
                RollNumber = dto.RollNumber,
                Address = dto.Address,
                City = dto.City,
                State = dto.State,
                PhotoPath = photoPath,
                Username = dto.Username,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                CreatedAt = DateTime.UtcNow
            };

            var created = await repo.CreateAsync(student);
            return ApiResponse<StudentResponseDto>.SuccessResponse(
                Map(created), "Student created successfully.", 201);
        }

        public async Task<ApiResponse<StudentResponseDto>> UpdateAsync(int id, StudentUpdateDto dto)
        {
            var existing = await repo.GetByIdAsync(id);
            if (existing == null)
                return ApiResponse<StudentResponseDto>.FailResponse(
                    $"Student with ID {id} not found.", 404);

            if (!string.IsNullOrEmpty(dto.Email) && dto.Email != existing.Email)
            {
                var emailTaken = await repo.GetByEmailAsync(dto.Email);
                if (emailTaken != null)
                    return ApiResponse<StudentResponseDto>.FailResponse(
                        "A student with this email already exists.");
            }

            // Handle photo update
            if (dto.Photo != null)
            {
                try
                {
                    PhotoHelper.DeletePhoto(existing.PhotoPath, env);
                    existing.PhotoPath = await PhotoHelper.SavePhotoAsync(dto.Photo, env);
                }
                catch (InvalidOperationException ex)
                {
                    return ApiResponse<StudentResponseDto>.FailResponse(ex.Message);
                }
            }

            existing.FirstName = dto.FirstName ?? existing.FirstName;
            existing.LastName = dto.LastName ?? existing.LastName;
            existing.Email = dto.Email ?? existing.Email;
            existing.PhoneNumber = dto.PhoneNumber ?? existing.PhoneNumber;
            existing.DateOfBirth = dto.DateOfBirth ?? existing.DateOfBirth;
            existing.Department = dto.Department ?? existing.Department;
            existing.EnrollmentYear = dto.EnrollmentYear ?? existing.EnrollmentYear;
            existing.RollNumber = dto.RollNumber ?? existing.RollNumber;
            existing.Address = dto.Address ?? existing.Address;
            existing.City = dto.City ?? existing.City;
            existing.State = dto.State ?? existing.State;
            existing.IsActive = dto.IsActive;
            existing.UpdatedAt = DateTime.UtcNow;

            var updated = await repo.UpdateAsync(existing);
            return ApiResponse<StudentResponseDto>.SuccessResponse(
                Map(updated!), "Student updated successfully.");
        }

        public async Task<ApiResponse<bool>> DeleteAsync(int id)
        {
            var student = await repo.GetByIdAsync(id);
            if (student == null)
                return ApiResponse<bool>.FailResponse(
                    $"Student with ID {id} not found.", 404);

            PhotoHelper.DeletePhoto(student.PhotoPath, env);
            await repo.DeleteAsync(id);

            return ApiResponse<bool>.SuccessResponse(true, "Student deleted successfully.");
        }

        private static StudentResponseDto Map(Student s) => new()
        {
            Id = s.Id,
            FirstName = s.FirstName,
            LastName = s.LastName,
            Email = s.Email,
            PhoneNumber = s.PhoneNumber,
            DateOfBirth = s.DateOfBirth,
            Department = s.Department,
            EnrollmentYear = s.EnrollmentYear,
            RollNumber = s.RollNumber,
            IsActive = s.IsActive,
            CreatedAt = s.CreatedAt,
            UpdatedAt = s.UpdatedAt,
            PhotoPath = s.PhotoPath,
            Address = s.Address,
            City = s.City,
            State = s.State,
            Username = s.Username
        };
    }
}