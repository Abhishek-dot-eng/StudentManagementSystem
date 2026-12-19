using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagement.Web.Constants;
using StudentManagement.Web.Models;
using StudentManagement.Web.Services;

namespace StudentManagement.Web.Controllers;

public class CourseController : Controller
{
    private readonly ICourseService _courseService;
    private readonly ILogger<CourseController> _logger;

    public CourseController(ICourseService courseService, ILogger<CourseController> logger)
    {
        _courseService = courseService;
        _logger = logger;
    }

    public async Task<IActionResult> Index(string? search)
    {
        ViewBag.Search = search;
        var courses = await _courseService.GetCoursesAsync(search);
        return View(courses);
    }

    public IActionResult Create() => View(new Course { DurationInMonths = 6 });

    [HttpPost]
    public async Task<IActionResult> Create([Bind("Name,Description,Fee,DurationInMonths")] Course course)
    {
        if (ModelState.IsValid && await _courseService.NameExistsAsync(course.Name))
            ModelState.AddModelError(nameof(Course.Name), "A course with this name already exists.");

        if (!ModelState.IsValid) return View(course);

        try
        {
            await _courseService.AddAsync(course);
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Failed to create course {Name}.", course.Name);
            ModelState.AddModelError(string.Empty, "Could not save the course. Please try again.");
            return View(course);
        }

        _logger.LogInformation("Course {CourseId} created by {User}.", course.CourseId, User.Identity?.Name);
        TempData["SuccessMessage"] = "Course created successfully!";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var course = await _courseService.GetByIdAsync(id);
        if (course == null) return NotFound();
        return View(course);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, [Bind("CourseId,Name,Description,Fee,DurationInMonths")] Course course)
    {
        if (id != course.CourseId) return BadRequest();

        if (ModelState.IsValid && await _courseService.NameExistsAsync(course.Name, course.CourseId))
            ModelState.AddModelError(nameof(Course.Name), "A course with this name already exists.");

        if (!ModelState.IsValid) return View(course);

        try
        {
            if (!await _courseService.UpdateAsync(course)) return NotFound();
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Failed to update course {CourseId}.", course.CourseId);
            ModelState.AddModelError(string.Empty, "Could not save the changes. Please try again.");
            return View(course);
        }

        _logger.LogInformation("Course {CourseId} updated by {User}.", course.CourseId, User.Identity?.Name);
        TempData["SuccessMessage"] = "Course updated successfully!";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> Delete(int id)
    {
        var course = await _courseService.GetByIdAsync(id);
        if (course == null) return NotFound();
        return View(course);
    }

    [Authorize(Roles = AppRoles.Admin)]
    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            var (success, error) = await _courseService.DeleteAsync(id);

            if (success)
            {
                _logger.LogWarning("Course {CourseId} deleted by {User}.", id, User.Identity?.Name);
                TempData["SuccessMessage"] = "Course deleted successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = error;
            }
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Failed to delete course {CourseId}.", id);
            TempData["ErrorMessage"] = "Could not delete the course. Please try again.";
        }

        return RedirectToAction(nameof(Index));
    }
}