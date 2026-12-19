using StudentManagement.Web.Models;
using StudentManagement.Web.ViewModels;

namespace StudentManagement.Web.Services;

public interface IStudentService
{
    Task AddStudentAsync(Student student);
    Task<PagedResult<Student>> GetStudentsAsync(string? search, string? sort, int page, int pageSize);
    Task<Student?> GetStudentByIdAsync(int id);
    Task<bool> UpdateStudentAsync(Student student);
    Task<(bool Success, string? Error)> DeleteStudentAsync(int id);
    Task<bool> EmailExistsAsync(string email, int? excludeId = null);
}