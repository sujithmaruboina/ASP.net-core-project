using Microsoft.EntityFrameworkCore;
using StudentManagement.Data;
using StudentManagement.Models;
using StudentManagement.Repositories.Interfaces;

namespace StudentManagement.Repositories
{
    public class StudentRepository(AppDbContext context) : IStudentRepository
    {
        public async Task<IEnumerable<Student>> GetAllAsync(
            int page, int pageSize, string? search, bool? isActive, string? department)
        {
            var query = context.Students.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.ToLower();
                query = query.Where(x =>
                    x.FirstName.ToLower().Contains(s) ||
                    x.LastName.ToLower().Contains(s) ||
                    x.Email.ToLower().Contains(s) ||
                    x.Department.ToLower().Contains(s) ||
                    x.RollNumber.ToLower().Contains(s));
            }

            if (isActive.HasValue)
                query = query.Where(x => x.IsActive == isActive.Value);

            if (!string.IsNullOrWhiteSpace(department))
                query = query.Where(x => x.Department == department);

            return await query
                .OrderByDescending(x => x.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<Student?> GetByIdAsync(int id)
            => await context.Students.FindAsync(id);

        public async Task<Student?> GetByEmailAsync(string email)
            => await context.Students
                .FirstOrDefaultAsync(x => x.Email.ToLower() == email.ToLower());

        public async Task<Student?> GetByUsernameAsync(string username)
            => await context.Students
                .FirstOrDefaultAsync(x => x.Username != null &&
                    x.Username.ToLower() == username.ToLower());

        public async Task<Student> CreateAsync(Student student)
        {
            context.Students.Add(student);
            await context.SaveChangesAsync();
            return student;
        }

        public async Task<Student?> UpdateAsync(Student student)
        {
            var existing = await context.Students.FindAsync(student.Id);
            if (existing == null) return null;

            existing.FirstName = student.FirstName;
            existing.LastName = student.LastName;
            existing.Email = student.Email;
            existing.PhoneNumber = student.PhoneNumber;
            existing.DateOfBirth = student.DateOfBirth;
            existing.Department = student.Department;
            existing.EnrollmentYear = student.EnrollmentYear;
            existing.RollNumber = student.RollNumber;
            existing.IsActive = student.IsActive;
            existing.Address = student.Address;
            existing.City = student.City;
            existing.State = student.State;
            existing.PhotoPath = student.PhotoPath;
            existing.UpdatedAt = DateTime.UtcNow;

            await context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var student = await context.Students.FindAsync(id);
            if (student == null) return false;

            context.Students.Remove(student);
            await context.SaveChangesAsync();
            return true;
        }

        public async Task<int> GetTotalCountAsync(
            string? search, bool? isActive, string? department)
        {
            var query = context.Students.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.ToLower();
                query = query.Where(x =>
                    x.FirstName.ToLower().Contains(s) ||
                    x.LastName.ToLower().Contains(s) ||
                    x.Email.ToLower().Contains(s) ||
                    x.Department.ToLower().Contains(s) ||
                    x.RollNumber.ToLower().Contains(s));
            }

            if (isActive.HasValue)
                query = query.Where(x => x.IsActive == isActive.Value);

            if (!string.IsNullOrWhiteSpace(department))
                query = query.Where(x => x.Department == department);

            return await query.CountAsync();
        }
    }
}