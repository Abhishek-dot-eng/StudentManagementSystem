namespace StudentManagement.Web.ViewModels;

public class StudentDashboardViewModel
{
    public int TotalStudents { get; set; }

    public int TotalCourses { get; set; }

    public decimal TotalFeesCollected { get; set; }

    public string WelcomeMessage { get; set; } = string.Empty;
}