using StudentManagement.Web.Models;
using StudentManagement.Web.ViewModels;

namespace StudentManagement.Web.Services;

public interface ICourseService
{
    Task<List<CourseListItemViewModel>> GetCoursesAsync(string? search);
    Task<List<Course>> GetAllAsync();
    Task<Course?> GetByIdAsync(int id);
    Task<bool> NameExistsAsync(string name, int? excludeId = null);
    Task AddAsync(Course course);
    Task<bool> UpdateAsync(Course course);
    Task<(bool Success, string? Error)> DeleteAsync(int id);
}