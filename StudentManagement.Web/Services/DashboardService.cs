using Microsoft.EntityFrameworkCore;
using StudentManagement.Web.Data;
using StudentManagement.Web.ViewModels;

namespace StudentManagement.Web.Services;

public class DashboardService : IDashboardService
{
    private readonly StudentDbContext _context;

    public DashboardService(StudentDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardViewModel> GetDashboardAsync()
    {
        int totalStudents = await _context.Students.CountAsync();
        int totalCourses = await _context.Courses.CountAsync();

        decimal totalFees = await _context.Students
            .SumAsync(s => (decimal?)s.Course!.Fee) ?? 0;

        decimal collected = await _context.Payments
            .SumAsync(p => (decimal?)p.Amount) ?? 0;

        int pendingStudents = await _context.Students
            .CountAsync(s => s.Payments.Sum(p => p.Amount) < s.Course!.Fee);

        var recent = await _context.Students
            .AsNoTracking()
            .OrderByDescending(s => s.RegisteredOn)
            .ThenByDescending(s => s.StudentId)
            .Take(5)
            .Select(s => new RecentStudentViewModel
            {
                StudentId = s.StudentId,
                Name = s.Name,
                CourseName = s.Course!.Name,
                RegisteredOn = s.RegisteredOn
            })
            .ToListAsync();

        var topCourses = await _context.Courses
            .AsNoTracking()
            .OrderByDescending(c => c.Students.Count)
            .ThenBy(c => c.Name)
            .Take(5)
            .Select(c => new CourseEnrollmentViewModel
            {
                Name = c.Name,
                StudentCount = c.Students.Count
            })
            .ToListAsync();

        return new DashboardViewModel
        {
            TotalStudents = totalStudents,
            TotalCourses = totalCourses,
            TotalFees = totalFees,
            TotalCollected = collected,
            StudentsWithPendingFees = pendingStudents,
            RecentStudents = recent,
            TopCourses = topCourses
        };
    }
}