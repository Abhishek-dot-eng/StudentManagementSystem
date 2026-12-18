using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagement.Web.Models;
using StudentManagement.Web.Services;
using StudentManagement.Web.ViewModels;

namespace StudentManagement.Web.Controllers;

public class StudentController : Controller
{
    private const int PageSize = 5;
    private readonly IStudentService _studentService;

    public StudentController(IStudentService studentService)
    {
        _studentService = studentService;
    }

    // Dashboard (still hardcoded; replaced in the dashboard phase)
    public IActionResult Index()
    {
        var dashboard = new StudentDashboardViewModel
        {
            TotalStudents = 150,
            TotalCourses = 8,
            TotalFeesCollected = 750000,
            WelcomeMessage = _studentService.GetWelcomeMessage()
        };
        return View(dashboard);
    }

    public async Task<IActionResult> List(string? search, string? sort, int page = 1)
    {
        var result = await _studentService.GetStudentsAsync(search, sort, page, PageSize);

        var model = new StudentListViewModel
        {
            Students = result,
            Search = search,
            Sort = sort
        };
        return View(model);
    }

    public async Task<IActionResult> Details(int id)
    {
        var student = await _studentService.GetStudentByIdAsync(id);
        if (student == null) return NotFound();
        return View(student);
    }

    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name,Age,Email,Course,Fees")] Student student)
    {
        if (!ModelState.IsValid) return View(student);

        try
        {
            await _studentService.AddStudentAsync(student);
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(string.Empty, "Could not save the student. Please try again.");
            return View(student);
        }

        TempData["SuccessMessage"] = "Student registered successfully!";
        return RedirectToAction(nameof(Create));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var student = await _studentService.GetStudentByIdAsync(id);
        if (student == null) return NotFound();
        return View(student);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("StudentId,Name,Age,Email,Course,Fees")] Student student)
    {
        if (id != student.StudentId) return BadRequest();
        if (!ModelState.IsValid) return View(student);

        try
        {
            if (!await _studentService.UpdateStudentAsync(student)) return NotFound();
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(string.Empty, "Could not save the changes. Please try again.");
            return View(student);
        }

        TempData["SuccessMessage"] = "Student updated successfully!";
        return RedirectToAction(nameof(Details), new { id = student.StudentId });
    }

    public async Task<IActionResult> Delete(int id)
    {
        var student = await _studentService.GetStudentByIdAsync(id);
        if (student == null) return NotFound();
        return View(student);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        if (!await _studentService.DeleteStudentAsync(id)) return NotFound();

        TempData["SuccessMessage"] = "Student deleted successfully!";
        return RedirectToAction(nameof(List));
    }
}