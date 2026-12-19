using Microsoft.EntityFrameworkCore;
using StudentManagement.Web.Data;
using StudentManagement.Web.Models;
using StudentManagement.Web.ViewModels;

namespace StudentManagement.Web.Services;

public class CourseService : ICourseService
{
    private readonly StudentDbContext _context;

    public CourseService(StudentDbContext context)
    {
        _context = context;
    }

    public async Task<List<CourseListItemViewModel>> GetCoursesAsync(string? search)
    {
        IQueryable<Course> query = _context.Courses.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim();
            query = query.Where(c => c.Name.Contains(search));
        }

        return await query
            .OrderBy(c => c.Name)
            .Select(c => new CourseListItemViewModel
            {
                CourseId = c.CourseId,
                Name = c.Name,
                Fee = c.Fee,
                DurationInMonths = c.DurationInMonths,
                StudentCount = c.Students.Count
            })
            .ToListAsync();
    }

    public async Task<List<Course>> GetAllAsync()
    {
        return await _context.Courses.AsNoTracking().OrderBy(c => c.Name).ToListAsync();
    }

    public async Task<Course?> GetByIdAsync(int id)
    {
        return await _context.Courses.AsNoTracking().FirstOrDefaultAsync(c => c.CourseId == id);
    }

    public async Task<bool> NameExistsAsync(string name, int? excludeId = null)
    {
        name = name.Trim();
        return await _context.Courses
            .AnyAsync(c => c.Name == name && (excludeId == null || c.CourseId != excludeId));
    }

    public async Task AddAsync(Course course)
    {
        course.Name = course.Name.Trim();
        _context.Courses.Add(course);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> UpdateAsync(Course course)
    {
        var existing = await _context.Courses.FindAsync(course.CourseId);
        if (existing == null) return false;

        existing.Name = course.Name.Trim();
        existing.Description = course.Description;
        existing.Fee = course.Fee;
        existing.DurationInMonths = course.DurationInMonths;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<(bool Success, string? Error)> DeleteAsync(int id)
    {
        var course = await _context.Courses.FindAsync(id);
        if (course == null) return (false, "Course not found.");

        if (await _context.Students.AnyAsync(s => s.CourseId == id))
            return (false, "This course has students enrolled. Move or delete those students first.");

        _context.Courses.Remove(course);
        await _context.SaveChangesAsync();
        return (true, null);
    }
}