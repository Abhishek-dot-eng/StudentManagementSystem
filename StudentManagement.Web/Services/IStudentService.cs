using StudentManagement.Web.Models;
using StudentManagement.Web.ViewModels;

namespace StudentManagement.Web.Services;

public interface IStudentService
{
    string GetWelcomeMessage();
    Task AddStudentAsync(Student student);
    Task<PagedResult<Student>> GetStudentsAsync(string? search, string? sort, int page, int pageSize);
    Task<Student?> GetStudentByIdAsync(int id);
    Task<bool> UpdateStudentAsync(Student student);
    Task<bool> DeleteStudentAsync(int id);
}