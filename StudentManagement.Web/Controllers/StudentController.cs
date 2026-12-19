using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentManagement.Web.Models;
using StudentManagement.Web.Services;
using StudentManagement.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using StudentManagement.Web.Constants;

namespace StudentManagement.Web.Controllers;

public class StudentController : Controller
{
    private const int PageSize = 5;
    private readonly IStudentService _studentService;
    private readonly ICourseService _courseService;

    public StudentController(IStudentService studentService, ICourseService courseService)
    {
        _studentService = studentService;
        _courseService = courseService;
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

    public async Task<IActionResult> Create()
    {
        await LoadCoursesAsync(null);
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name,Age,Email,CourseId")] Student student)
    {
        if (!ModelState.IsValid)
        {
            await LoadCoursesAsync(student.CourseId);
            return View(student);
        }

        try
        {
            await _studentService.AddStudentAsync(student);
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(string.Empty, "Could not save the student. Please try again.");
            await LoadCoursesAsync(student.CourseId);
            return View(student);
        }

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
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("StudentId,Name,Age,Email,CourseId")] Student student)
    {
        if (id != student.StudentId) return BadRequest();

        if (!ModelState.IsValid)
        {
            await LoadCoursesAsync(student.CourseId);
            return View(student);
        }

        try
        {
            if (!await _studentService.UpdateStudentAsync(student)) return NotFound();
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(string.Empty, "Could not save the changes. Please try again.");
            await LoadCoursesAsync(student.CourseId);
            return View(student);
        }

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

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        if (!await _studentService.DeleteStudentAsync(id)) return NotFound();

        TempData["SuccessMessage"] = "Student deleted successfully!";
        return RedirectToAction(nameof(List));
    }

    private async Task LoadCoursesAsync(int? selectedId)
    {
        var courses = await _courseService.GetAllAsync();
        ViewBag.Courses = new SelectList(courses, "CourseId", "Name", selectedId);
    }
}