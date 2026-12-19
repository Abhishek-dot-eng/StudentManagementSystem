using System.ComponentModel.DataAnnotations;
using StudentManagement.Web.Models;
using StudentManagement.Web.ViewModels;

namespace StudentManagement.Tests;

public class ModelValidationTests
{
    private static List<ValidationResult> Validate(object model)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(model, new ValidationContext(model), results, validateAllProperties: true);
        return results;
    }

    private static Student ValidStudent() => new()
    {
        Name = "Aarav Sharma",
        Age = 20,
        Email = "aarav@example.com",
        CourseId = 1
    };

    [Fact]
    public void Student_Valid_HasNoErrors()
    {
        Assert.Empty(Validate(ValidStudent()));
    }

    [Theory]
    [InlineData(4)]
    [InlineData(101)]
    public void Student_AgeOutOfRange_IsInvalid(int age)
    {
        var student = ValidStudent();
        student.Age = age;

        Assert.Contains(Validate(student), r => r.MemberNames.Contains(nameof(Student.Age)));
    }

    [Theory]
    [InlineData(5)]
    [InlineData(100)]
    public void Student_AgeAtBoundary_IsValid(int age)
    {
        var student = ValidStudent();
        student.Age = age;

        Assert.Empty(Validate(student));
    }

    [Theory]
    [InlineData("")]
    [InlineData("ab")]
    public void Student_BadName_IsInvalid(string name)
    {
        var student = ValidStudent();
        student.Name = name;

        Assert.Contains(Validate(student), r => r.MemberNames.Contains(nameof(Student.Name)));
    }

    [Theory]
    [InlineData("")]
    [InlineData("not-an-email")]
    public void Student_BadEmail_IsInvalid(string email)
    {
        var student = ValidStudent();
        student.Email = email;

        Assert.Contains(Validate(student), r => r.MemberNames.Contains(nameof(Student.Email)));
    }

    [Fact]
    public void Student_NoCourseSelected_IsInvalid()
    {
        var student = ValidStudent();
        student.CourseId = 0;

        Assert.Contains(Validate(student), r => r.MemberNames.Contains(nameof(Student.CourseId)));
    }

    [Fact]
    public void Course_NegativeFee_IsInvalid()
    {
        var course = new Course { Name = "Test Course", Fee = -1m, DurationInMonths = 6 };

        Assert.Contains(Validate(course), r => r.MemberNames.Contains(nameof(Course.Fee)));
    }

    [Fact]
    public void Course_DurationOutOfRange_IsInvalid()
    {
        var course = new Course { Name = "Test Course", Fee = 1000m, DurationInMonths = 0 };

        Assert.Contains(Validate(course), r => r.MemberNames.Contains(nameof(Course.DurationInMonths)));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-50)]
    public void Payment_NonPositiveAmount_IsInvalid(int amount)
    {
        var model = new PaymentCreateViewModel { StudentId = 1, Amount = amount };

        Assert.Contains(Validate(model), r => r.MemberNames.Contains(nameof(PaymentCreateViewModel.Amount)));
    }

    [Theory]
    [InlineData(1000, 0, "Unpaid", 1000)]
    [InlineData(1000, 400, "Partial", 600)]
    [InlineData(1000, 1000, "Paid", 0)]
    [InlineData(1000, 1200, "Paid", 0)]
    public void FeeSummary_ComputesStatusAndPending(int total, int paid, string status, int pending)
    {
        var summary = new FeeSummaryViewModel { TotalFee = total, TotalPaid = paid };

        Assert.Equal(status, summary.Status);
        Assert.Equal((decimal)pending, summary.Pending);
    }
}