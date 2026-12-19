using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagement.Web.Models;
using StudentManagement.Web.Services;
using Microsoft.AspNetCore.Authorization;
using StudentManagement.Web.Constants;

namespace StudentManagement.Web.Controllers;

public class CourseController : Controller
{
    private readonly ICourseService _courseService;

    public CourseController(ICourseService courseService)
    {
        _courseService = courseService;
    }

    public async Task<IActionResult> Index(string? search)
    {
        ViewBag.Search = search;
        var courses = await _courseService.GetCoursesAsync(search);
        return View(courses);
    }

    public IActionResult Create() => View(new Course { DurationInMonths = 6 });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name,Description,Fee,DurationInMonths")] Course course)
    {
        if (await _courseService.NameExistsAsync(course.Name))
            ModelState.AddModelError(nameof(Course.Name), "A course with this name already exists.");

        if (!ModelState.IsValid) return View(course);

        try
        {
            await _courseService.AddAsync(course);
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(string.Empty, "Could not save the course. Please try again.");
            return View(course);
        }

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
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("CourseId,Name,Description,Fee,DurationInMonths")] Course course)
    {
        if (id != course.CourseId) return BadRequest();

        if (await _courseService.NameExistsAsync(course.Name, course.CourseId))
            ModelState.AddModelError(nameof(Course.Name), "A course with this name already exists.");

        if (!ModelState.IsValid) return View(course);

        try
        {
            if (!await _courseService.UpdateAsync(course)) return NotFound();
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(string.Empty, "Could not save the changes. Please try again.");
            return View(course);
        }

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

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var (success, error) = await _courseService.DeleteAsync(id);

        if (success)
            TempData["SuccessMessage"] = "Course deleted successfully!";
        else
            TempData["ErrorMessage"] = error;

        return RedirectToAction(nameof(Index));
    }
}