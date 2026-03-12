using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentManagement.DTOs;
using StudentManagement.Services.Interfaces;

namespace StudentManagement.Controllers
{
    [Authorize]
    public class StudentsController(IStudentService studentService) : Controller
    {
        public async Task<IActionResult> Index(
            int page = 1, string? search = null,
            bool? isActive = null, string? department = null)
        {
            var result = await studentService.GetAllAsync(page, 10, search, isActive, department);
            ViewBag.Search = search;
            ViewBag.IsActive = isActive;
            ViewBag.Department = department;
            return View(result.Data);
        }

        public async Task<IActionResult> Details(int id)
        {
            var result = await studentService.GetByIdAsync(id);
            if (!result.Success) return NotFound();
            return View(result.Data);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Create() => View(new StudentCreateDto());

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(StudentCreateDto dto)
        {
            if (!ModelState.IsValid) return View(dto);

            var result = await studentService.CreateAsync(dto);
            if (!result.Success)
            {
                ModelState.AddModelError("", result.Message);
                return View(dto);
            }

            TempData["Success"] = "Student created successfully!";
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var result = await studentService.GetByIdAsync(id);
            if (!result.Success) return NotFound();

            var dto = new StudentUpdateDto
            {
                FirstName = result.Data!.FirstName,
                LastName = result.Data.LastName,
                Email = result.Data.Email,
                PhoneNumber = result.Data.PhoneNumber,
                DateOfBirth = result.Data.DateOfBirth,
                Department = result.Data.Department,
                EnrollmentYear = result.Data.EnrollmentYear,
                RollNumber = result.Data.RollNumber,
                Address = result.Data.Address,
                City = result.Data.City,
                State = result.Data.State,
                IsActive = result.Data.IsActive
            };

            ViewBag.StudentId = id;
            ViewBag.FullName = result.Data.FullName;
            ViewBag.PhotoPath = result.Data.PhotoPath;
            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, StudentUpdateDto dto)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.StudentId = id;
                ViewBag.PhotoPath = null;
                return View(dto);
            }

            var result = await studentService.UpdateAsync(id, dto);
            if (!result.Success)
            {
                ModelState.AddModelError("", result.Message);
                ViewBag.StudentId = id;
                ViewBag.PhotoPath = null;
                return View(dto);
            }

            TempData["Success"] = "Student updated successfully!";
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await studentService.GetByIdAsync(id);
            if (!result.Success) return NotFound();
            return View(result.Data);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await studentService.DeleteAsync(id);
            TempData["Success"] = "Student deleted successfully!";
            return RedirectToAction(nameof(Index));
        }
    }
}