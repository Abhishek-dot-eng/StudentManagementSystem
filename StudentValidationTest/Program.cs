using System.ComponentModel.DataAnnotations;
using StudentManagement.Web.Models;

Student student = new Student
{
    Name = "Abhishek",
    Age = -5,
    Email = "abc123",
    Course = "Computer Science",
    Fees = 50000
};

var context = new ValidationContext(student);

var errors = new List<ValidationResult>();

bool isValid = Validator.TryValidateObject(
    student,
    context,
    errors,
    validateAllProperties: true
);

if (isValid)
{
    Console.WriteLine("Student details are valid.");
}
else
{
    Console.WriteLine("Student validation failed.");

    foreach (var error in errors)
    {
        Console.WriteLine(error.ErrorMessage);
    }
}