using Microsoft.EntityFrameworkCore;
using StudentManagement.Data;
using StudentManagement.Models;
using StudentManagement.Repositories.Interfaces;

namespace StudentManagement.Repositories
{
    public class FeeRepository(AppDbContext context) : IFeeRepository
    {
        public async Task<IEnumerable<Fee>> GetByStudentIdAsync(int studentId)
            => await context.Fees
                .Where(f => f.StudentId == studentId)
                .OrderByDescending(f => f.CreatedAt)
                .ToListAsync();

        public async Task<Fee?> GetByIdAsync(int id)
            => await context.Fees.FindAsync(id);

        public async Task<Fee> CreateAsync(Fee fee)
        {
            context.Fees.Add(fee);
            await context.SaveChangesAsync();
            return fee;
        }

        public async Task<Fee?> UpdateAsync(Fee fee)
        {
            var existing = await context.Fees.FindAsync(fee.Id);
            if (existing == null) return null;

            existing.FeeType = fee.FeeType;
            existing.TotalAmount = fee.TotalAmount;
            existing.PaidAmount = fee.PaidAmount;
            existing.DueDate = fee.DueDate;
            existing.IsPaid = fee.PaidAmount >= fee.TotalAmount;
            existing.Remarks = fee.Remarks;
            existing.PaidAt = existing.IsPaid ? DateTime.UtcNow : null;

            await context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var fee = await context.Fees.FindAsync(id);
            if (fee == null) return false;
            context.Fees.Remove(fee);
            await context.SaveChangesAsync();
            return true;
        }
    }
}