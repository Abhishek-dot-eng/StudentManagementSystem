namespace StudentManagement.Web.ViewModels;

public class CourseListItemViewModel
{
    public int CourseId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Fee { get; set; }
    public int DurationInMonths { get; set; }
    public int StudentCount { get; set; }
}