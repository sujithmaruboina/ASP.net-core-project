using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentManagement.DTOs;
using StudentManagement.Models;
using StudentManagement.Repositories.Interfaces;

namespace StudentManagement.Controllers
{
    [Authorize(Roles = "Admin")]
    public class FeeController(IFeeRepository feeRepo, IStudentRepository studentRepo) : Controller
    {
        // GET: /Fee/Student/5
        public async Task<IActionResult> Student(int id)
        {
            var student = await studentRepo.GetByIdAsync(id);
            if (student == null) return NotFound();

            var fees = await feeRepo.GetByStudentIdAsync(id);

            var feeDtos = fees.Select(f => new FeeResponseDto
            {
                Id = f.Id,
                StudentId = f.StudentId,
                StudentName = $"{student.FirstName} {student.LastName}",
                FeeType = f.FeeType,
                TotalAmount = f.TotalAmount,
                PaidAmount = f.PaidAmount,
                PendingAmount = f.PendingAmount,
                DueDate = f.DueDate,
                IsPaid = f.IsPaid,
                Remarks = f.Remarks,
                CreatedAt = f.CreatedAt,
                PaidAt = f.PaidAt
            }).ToList();

            ViewBag.Student = new StudentResponseDto
            {
                Id = student.Id,
                FirstName = student.FirstName,
                LastName = student.LastName,
                Email = student.Email
            };

            ViewBag.Summary = new
            {
                TotalFees = feeDtos.Sum(f => f.TotalAmount),
                PaidAmount = feeDtos.Sum(f => f.PaidAmount),
                PendingAmount = feeDtos.Sum(f => f.PendingAmount),
                PendingRecords = feeDtos.Count(f => !f.IsPaid)
            };

            return View(feeDtos);
        }

        // GET: /Fee/Add?studentId=5
        public async Task<IActionResult> Add(int studentId)
        {
            var student = await studentRepo.GetByIdAsync(studentId);
            if (student == null) return NotFound();

            ViewBag.StudentId = studentId;
            ViewBag.StudentName = $"{student.FirstName} {student.LastName}";

            return View(new FeeCreateDto { StudentId = studentId, DueDate = DateTime.Today });
        }

        // POST: /Fee/Add
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(FeeCreateDto dto)
        {
            if (!ModelState.IsValid)
            {
                var student = await studentRepo.GetByIdAsync(dto.StudentId);
                ViewBag.StudentId = dto.StudentId;
                ViewBag.StudentName = student != null ? $"{student.FirstName} {student.LastName}" : "";
                return View(dto);
            }

            var fee = new Fee
            {
                StudentId = dto.StudentId,
                FeeType = dto.FeeType,
                TotalAmount = dto.TotalAmount,
                PaidAmount = dto.PaidAmount,
                DueDate = dto.DueDate,
                IsPaid = dto.PaidAmount >= dto.TotalAmount,
                Remarks = dto.Remarks,
                CreatedAt = DateTime.UtcNow,
                PaidAt = dto.PaidAmount >= dto.TotalAmount ? DateTime.UtcNow : null
            };

            await feeRepo.CreateAsync(fee);
            TempData["Success"] = "Fee record added successfully.";
            return RedirectToAction(nameof(Student), new { id = dto.StudentId });
        }

        // POST: /Fee/UpdatePayment
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdatePayment(int id, decimal paidAmount, int studentId)
        {
            var fee = await feeRepo.GetByIdAsync(id);
            if (fee == null) return NotFound();

            fee.PaidAmount = paidAmount;
            fee.IsPaid = paidAmount >= fee.TotalAmount;
            fee.PaidAt = fee.IsPaid ? DateTime.UtcNow : null;

            await feeRepo.UpdateAsync(fee);
            TempData["Success"] = "Payment updated successfully.";
            return RedirectToAction(nameof(Student), new { id = studentId });
        }

        // POST: /Fee/Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, int studentId)
        {
            await feeRepo.DeleteAsync(id);
            TempData["Success"] = "Fee record deleted.";
            return RedirectToAction(nameof(Student), new { id = studentId });
        }
    }
}