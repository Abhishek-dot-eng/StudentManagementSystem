using StudentManagement.Web.ViewModels;

namespace StudentManagement.Web.Services;

public interface IDashboardService
{
    Task<DashboardViewModel> GetDashboardAsync();
}