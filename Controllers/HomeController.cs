using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentManagement.Services.Interfaces;

namespace StudentManagement.Controllers
{
    [Authorize]
    public class HomeController(IStudentService studentService) : Controller
    {
        public async Task<IActionResult> Index()
        {
            // ✅ Added null for department parameter
            var result = await studentService.GetAllAsync(1, 5, null, true, null);
            var total = await studentService.GetAllAsync(1, 1000, null, null, null);

            ViewBag.TotalStudents = total.Data?.TotalCount ?? 0;
            ViewBag.ActiveStudents = result.Data?.TotalCount ?? 0;
            ViewBag.RecentStudents = result.Data?.Items ??
                Enumerable.Empty<DTOs.StudentResponseDto>();

            return View();
        }
    }
}