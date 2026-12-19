using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentManagement.Web.Constants;
using StudentManagement.Web.Models;
using StudentManagement.Web.Services;
using StudentManagement.Web.ViewModels;

namespace StudentManagement.Web.Controllers;

public class StudentController : Controller
{
    private const int PageSize = 5;
    private readonly IStudentService _studentService;
    private readonly ICourseService _courseService;
    private readonly ILogger<StudentController> _logger;

    public StudentController(
        IStudentService studentService,
        ICourseService courseService,
        ILogger<StudentController> logger)
    {
        _studentService = studentService;
        _courseService = courseService;
        _logger = logger;
    }

    public async Task<IActionResult> List(string? search, string? sort, int page = 1)
    {
        var result = await _studentService.GetStudentsAsync(search, sort, page, PageSize);

        return View(new StudentListViewModel
        {
            Students = result,
            Search = search,
            Sort = sort
        });
    }

    public async Task<IActionResult> Details(int id)
    {
        var student = await _studentService.GetStudentByIdAsync(id);
        if (student == null) return NotFound();
        return View(student);
    }

    public async Task<IActionResult> Create()
    {
        await LoadCoursesAsync(null);
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create([Bind("Name,Age,Email,CourseId")] Student student)
    {
        if (ModelState.IsValid) await ValidateBusinessRulesAsync(student, null);

        if (!ModelState.IsValid)
        {
            await LoadCoursesAsync(student.CourseId);
            return View(student);
        }

        try
        {
            await _studentService.AddStudentAsync(student);
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Failed to create student {Email}.", student.Email);
            ModelState.AddModelError(string.Empty, "Could not save the student. Please try again.");
            await LoadCoursesAsync(student.CourseId);
            return View(student);
        }

        _logger.LogInformation("Student {StudentId} created by {User}.", student.StudentId, User.Identity?.Name);
        TempData["SuccessMessage"] = "Student registered successfully!";
        return RedirectToAction(nameof(Create));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var student = await _studentService.GetStudentByIdAsync(id);
        if (student == null) return NotFound();

        await LoadCoursesAsync(student.CourseId);
        return View(student);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, [Bind("StudentId,Name,Age,Email,CourseId")] Student student)
    {
        if (id != student.StudentId) return BadRequest();

        if (ModelState.IsValid) await ValidateBusinessRulesAsync(student, student.StudentId);

        if (!ModelState.IsValid)
        {
            await LoadCoursesAsync(student.CourseId);
            return View(student);
        }

        try
        {
            if (!await _studentService.UpdateStudentAsync(student)) return NotFound();
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Failed to update student {StudentId}.", student.StudentId);
            ModelState.AddModelError(string.Empty, "Could not save the changes. Please try again.");
            await LoadCoursesAsync(student.CourseId);
            return View(student);
        }

        _logger.LogInformation("Student {StudentId} updated by {User}.", student.StudentId, User.Identity?.Name);
        TempData["SuccessMessage"] = "Student updated successfully!";
        return RedirectToAction(nameof(Details), new { id = student.StudentId });
    }

    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> Delete(int id)
    {
        var student = await _studentService.GetStudentByIdAsync(id);
        if (student == null) return NotFound();
        return View(student);
    }

    [Authorize(Roles = AppRoles.Admin)]
    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            var (success, error) = await _studentService.DeleteStudentAsync(id);

            if (success)
            {
                _logger.LogWarning("Student {StudentId} deleted by {User}.", id, User.Identity?.Name);
                TempData["SuccessMessage"] = "Student deleted successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = error;
            }
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Failed to delete student {StudentId}.", id);
            TempData["ErrorMessage"] = "Could not delete the student. Please try again.";
        }

        return RedirectToAction(nameof(List));
    }

    private async Task ValidateBusinessRulesAsync(Student student, int? excludeId)
    {
        if (await _studentService.EmailExistsAsync(student.Email, excludeId))
            ModelState.AddModelError(nameof(Student.Email), "A student with this email already exists.");

        if (await _courseService.GetByIdAsync(student.CourseId) == null)
            ModelState.AddModelError(nameof(Student.CourseId), "The selected course does not exist.");
    }

    private async Task LoadCoursesAsync(int? selectedId)
    {
        var courses = await _courseService.GetAllAsync();
        ViewBag.Courses = new SelectList(courses, "CourseId", "Name", selectedId);
    }
}