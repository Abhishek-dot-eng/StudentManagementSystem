using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace StudentManagement.Web.Models;

public class Course
{
    public int CourseId { get; set; }

    [Required(ErrorMessage = "Course name is required.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Course name must contain between 2 and 100 characters.")]
    [Display(Name = "Course Name")]
    public string Name { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
    public string? Description { get; set; }

    [Range(typeof(decimal), "0", "1000000", ErrorMessage = "Course fee must be between 0 and 1000000.")]
    [Display(Name = "Course Fee")]
    public decimal Fee { get; set; }

    [Range(1, 60, ErrorMessage = "Duration must be between 1 and 60 months.")]
    [Display(Name = "Duration (months)")]
    public int DurationInMonths { get; set; }

    [ValidateNever]
    public ICollection<Student> Students { get; set; } = new List<Student>();
}