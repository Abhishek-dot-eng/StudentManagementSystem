using Microsoft.EntityFrameworkCore;
using StudentManagement.Web.Data;
using StudentManagement.Web.Models;

namespace StudentManagement.Tests;

public static class TestDb
{
    // A fresh, empty database for every test
    public static StudentDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<StudentDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new StudentDbContext(options);
    }

    public static Course AddCourse(StudentDbContext db, string name = "Computer Science", decimal fee = 50000m)
    {
        var course = new Course { Name = name, Fee = fee, DurationInMonths = 6 };
        db.Courses.Add(course);
        db.SaveChanges();
        return course;
    }

    public static Student AddStudent(StudentDbContext db, Course course, string name = "Aarav Sharma")
    {
        var student = new Student
        {
            Name = name,
            Age = 20,
            Email = name.Replace(" ", "").ToLower() + "@example.com",
            CourseId = course.CourseId,
            RegisteredOn = DateTime.UtcNow
        };
        db.Students.Add(student);
        db.SaveChanges();
        return student;
    }

    public static Payment AddPayment(StudentDbContext db, Student student, decimal amount)
    {
        var payment = new Payment
        {
            StudentId = student.StudentId,
            Amount = amount,
            PaymentDate = DateTime.Today,
            Method = PaymentMethod.Cash
        };
        db.Payments.Add(payment);
        db.SaveChanges();
        return payment;
    }
}