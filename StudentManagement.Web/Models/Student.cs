using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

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
    [StringLength(254, ErrorMessage = "Email cannot exceed 254 characters.")]
    [Display(Name = "Email Address")]
    public string Email { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Please select a course.")]
    [Display(Name = "Course")]
    public int CourseId { get; set; }

    [ValidateNever]
    public Course? Course { get; set; }
    [ValidateNever]
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    public DateTime RegisteredOn { get; set; }
}