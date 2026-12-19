namespace StudentManagement.Web.ViewModels;

public class RecentStudentViewModel
{
    public int StudentId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string CourseName { get; set; } = string.Empty;
    public DateTime RegisteredOn { get; set; }
}

public class CourseEnrollmentViewModel
{
    public string Name { get; set; } = string.Empty;
    public int StudentCount { get; set; }
}

public class DashboardViewModel
{
    public int TotalStudents { get; set; }
    public int TotalCourses { get; set; }
    public decimal TotalFees { get; set; }
    public decimal TotalCollected { get; set; }
    public int StudentsWithPendingFees { get; set; }

    public decimal TotalPending => Math.Max(0, TotalFees - TotalCollected);

    public int CollectionRate =>
        TotalFees <= 0 ? 0 : (int)Math.Min(100, Math.Round(TotalCollected / TotalFees * 100));

    public List<RecentStudentViewModel> RecentStudents { get; set; } = new();
    public List<CourseEnrollmentViewModel> TopCourses { get; set; } = new();
}