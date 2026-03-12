using Microsoft.EntityFrameworkCore;
using StudentManagement.Data;
using StudentManagement.DTOs;
using StudentManagement.Models;
using StudentManagement.Services.Interfaces;

namespace StudentManagement.Services
{
    public class FeeService(AppDbContext context) : IFeeService
    {
        public async Task<ApiResponse<List<FeeResponseDto>>> GetByStudentAsync(int studentId)
        {
            var fees = await context.Fees
                .Include(f => f.Student)
                .Where(f => f.StudentId == studentId)
                .OrderByDescending(f => f.CreatedAt)
                .Select(f => Map(f))
                .ToListAsync();

            return ApiResponse<List<FeeResponseDto>>.SuccessResponse(fees);
        }

        public async Task<ApiResponse<FeeResponseDto>> CreateAsync(FeeCreateDto dto)
        {
            var student = await context.Students.FindAsync(dto.StudentId);
            if (student == null)
                return ApiResponse<FeeResponseDto>.FailResponse("Student not found.", 404);

            var fee = new Fee
            {
                StudentId = dto.StudentId,
                FeeType = dto.FeeType,
                TotalAmount = dto.TotalAmount,
                PaidAmount = dto.PaidAmount,
                DueDate = dto.DueDate,
                IsPaid = dto.PaidAmount >= dto.TotalAmount,
                Remarks = dto.Remarks,
                CreatedAt = DateTime.UtcNow
            };

            context.Fees.Add(fee);
            await context.SaveChangesAsync();

            await context.Entry(fee).Reference(f => f.Student).LoadAsync();
            return ApiResponse<FeeResponseDto>.SuccessResponse(Map(fee), "Fee added successfully.", 201);
        }

        public async Task<ApiResponse<FeeResponseDto>> UpdatePaymentAsync(int id, FeeUpdateDto dto)
        {
            var fee = await context.Fees
                .Include(f => f.Student)
                .FirstOrDefaultAsync(f => f.Id == id);

            if (fee == null)
                return ApiResponse<FeeResponseDto>.FailResponse("Fee record not found.", 404);

            if (dto.PaidAmount.HasValue)
            {
                fee.PaidAmount = dto.PaidAmount.Value;
                fee.IsPaid = fee.PaidAmount >= fee.TotalAmount;
                if (fee.IsPaid) fee.PaidAt = DateTime.UtcNow;
            }

            if (dto.IsPaid.HasValue) fee.IsPaid = dto.IsPaid.Value;
            if (dto.Remarks != null) fee.Remarks = dto.Remarks;

            await context.SaveChangesAsync();
            return ApiResponse<FeeResponseDto>.SuccessResponse(Map(fee), "Payment updated successfully.");
        }

        public async Task<ApiResponse<bool>> DeleteAsync(int id)
        {
            var fee = await context.Fees.FindAsync(id);
            if (fee == null)
                return ApiResponse<bool>.FailResponse("Fee record not found.", 404);

            context.Fees.Remove(fee);
            await context.SaveChangesAsync();
            return ApiResponse<bool>.SuccessResponse(true, "Fee deleted successfully.");
        }

        public async Task<ApiResponse<object>> GetFeeSummaryAsync(int studentId)
        {
            var fees = await context.Fees
                .Where(f => f.StudentId == studentId)
                .ToListAsync();

            var total = fees.Sum(f => f.TotalAmount);
            var paid = fees.Sum(f => f.PaidAmount);
            var pending = total - paid;

            return ApiResponse<object>.SuccessResponse(new
            {
                TotalFees = total,
                PaidAmount = paid,
                PendingAmount = pending,
                TotalRecords = fees.Count,
                PaidRecords = fees.Count(f => f.IsPaid),
                PendingRecords = fees.Count(f => !f.IsPaid)
            });
        }

        private static FeeResponseDto Map(Fee f) => new()
        {
            Id = f.Id,
            StudentId = f.StudentId,
            StudentName = f.Student?.FullName ?? string.Empty,
            FeeType = f.FeeType,
            TotalAmount = f.TotalAmount,
            PaidAmount = f.PaidAmount,
            PendingAmount = f.TotalAmount - f.PaidAmount,
            DueDate = f.DueDate,
            IsPaid = f.IsPaid,
            Remarks = f.Remarks,
            CreatedAt = f.CreatedAt,
            PaidAt = f.PaidAt
        };
    }
}
