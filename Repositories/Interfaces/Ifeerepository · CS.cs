using StudentManagement.Models;

namespace StudentManagement.Repositories.Interfaces
{
    public interface IFeeRepository
    {
        Task<IEnumerable<Fee>> GetByStudentIdAsync(int studentId);
        Task<Fee?> GetByIdAsync(int id);
        Task<Fee> CreateAsync(Fee fee);
        Task<Fee?> UpdateAsync(Fee fee);
        Task<bool> DeleteAsync(int id);
    }
}