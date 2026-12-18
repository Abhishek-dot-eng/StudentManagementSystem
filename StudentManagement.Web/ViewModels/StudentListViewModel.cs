using StudentManagement.Web.Models;

namespace StudentManagement.Web.ViewModels;

public class StudentListViewModel
{
    public PagedResult<Student> Students { get; set; } = new();
    public string? Search { get; set; }
    public string? Sort { get; set; }
}