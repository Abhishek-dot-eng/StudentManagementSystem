using System.ComponentModel.DataAnnotations;

namespace StudentManagement.Web.Models;

public class Student
{
    [Display(Name = "Student ID")]
    public int StudentId { get; set; }

    [Required(ErrorMessage = "Student name is required.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Name must contain between 3 and 100 characters.")]
    [Display(Name = "Student Name")]
    public string Name { get; set; } = string.Empty;

    [Range(5, 100, ErrorMessage = "Age must be between 5 and 100.")]
    [Display(Name = "Student Age")]
    public int Age { get; set; }

    [Required(ErrorMessage = "Email Address is required.")]
    [EmailAddress]
    [Display(Name = "Email Address")]
    [StringLength(254, ErrorMessage = "Email cannot exceed 254 characters.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Course name is required.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Course name must contain between 2 and 100 characters.")]
    [Display(Name = "Course Name")]
    public string Course { get; set; } = string.Empty;

    [Range(typeof(decimal), "0", "1000000", ErrorMessage = "Course fee must be between 0 and 1000000.")]
    [Display(Name = "Course Fees")]
    public decimal Fees { get; set; }
}