using StudentManagement.Models;

namespace StudentManagement.Repositories.Interfaces
{
    public interface IStudentRepository
    {
        Task<IEnumerable<Student>> GetAllAsync(int page, int pageSize, string? search, bool? isActive, string? department);
        Task<Student?> GetByIdAsync(int id);
        Task<Student?> GetByEmailAsync(string email);
        Task<Student?> GetByUsernameAsync(string username);
        Task<Student> CreateAsync(Student student);
        Task<Student?> UpdateAsync(Student student);
        Task<bool> DeleteAsync(int id);
        Task<int> GetTotalCountAsync(string? search, bool? isActive, string? department);
    }

    public interface IUserRepository
    {
        Task<User?> GetByUsernameAsync(string username);
        Task<User?> GetByIdAsync(int id);
        Task<User?> GetByEmailAsync(string email);
        Task<User> CreateAsync(User user);
        Task<bool> UsernameExistsAsync(string username);
        Task<IEnumerable<User>> GetAllAsync();  
        Task DeleteAsync(int id);                   }
}
// StudentManagement.Models;

namespace StudentManagement.Repositories.Interfaces
{
  /*  public interface IFeeRepository
    {
        Task<IEnumerable<Fee>> GetByStudentIdAsync(int studentId);
        Task<Fee?> GetByIdAsync(int id);
        Task<Fee> CreateAsync(Fee fee);
        Task<Fee?> UpdateAsync(Fee fee);
        Task<bool> DeleteAsync(int id);
    } */
}