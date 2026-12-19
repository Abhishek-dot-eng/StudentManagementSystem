using Microsoft.EntityFrameworkCore;
using StudentManagement.Web.Models;
using StudentManagement.Web.Services;

namespace StudentManagement.Tests;

public class StudentServiceTests
{
    [Fact]
    public async Task AddStudentAsync_TrimsFields_AndSetsRegisteredOn()
    {
        using var db = TestDb.CreateContext();
        var course = TestDb.AddCourse(db);
        var service = new StudentService(db);
        var before = DateTime.UtcNow.AddSeconds(-1);

        await service.AddStudentAsync(new Student
        {
            Name = "  Test User  ",
            Age = 20,
            Email = "  test@example.com ",
            CourseId = course.CourseId
        });

        var saved = await db.Students.SingleAsync();
        Assert.Equal("Test User", saved.Name);
        Assert.Equal("test@example.com", saved.Email);
        Assert.True(saved.RegisteredOn >= before);
    }

    [Fact]
    public async Task GetStudentsAsync_Search_FiltersByName()
    {
        using var db = TestDb.CreateContext();
        var course = TestDb.AddCourse(db);
        TestDb.AddStudent(db, course, "Aarav Sharma");
        TestDb.AddStudent(db, course, "Diya Patel");
        var service = new StudentService(db);

        var result = await service.GetStudentsAsync("Diya", null, 1, 5);

        Assert.Single(result.Items);
        Assert.Equal("Diya Patel", result.Items[0].Name);
    }

    [Fact]
    public async Task GetStudentsAsync_Search_FiltersByCourseName()
    {
        using var db = TestDb.CreateContext();
        var cs = TestDb.AddCourse(db, "Computer Science");
        var ds = TestDb.AddCourse(db, "Data Science");
        TestDb.AddStudent(db, cs, "Aarav Sharma");
        TestDb.AddStudent(db, ds, "Diya Patel");
        var service = new StudentService(db);

        var result = await service.GetStudentsAsync("Data", null, 1, 5);

        Assert.Single(result.Items);
        Assert.Equal("Diya Patel", result.Items[0].Name);
    }

    [Fact]
    public async Task GetStudentsAsync_Paginates()
    {
        using var db = TestDb.CreateContext();
        var course = TestDb.AddCourse(db);
        for (int i = 1; i <= 12; i++)
            TestDb.AddStudent(db, course, $"Student {i:00}");
        var service = new StudentService(db);

        var page2 = await service.GetStudentsAsync(null, null, 2, 5);

        Assert.Equal(12, page2.TotalCount);
        Assert.Equal(3, page2.TotalPages);
        Assert.Equal(2, page2.Page);
        Assert.Equal(5, page2.Items.Count);
        Assert.Equal("Student 06", page2.Items[0].Name);
    }

    [Fact]
    public async Task GetStudentsAsync_PageBeyondLast_IsClamped()
    {
        using var db = TestDb.CreateContext();
        var course = TestDb.AddCourse(db);
        for (int i = 1; i <= 6; i++)
            TestDb.AddStudent(db, course, $"Student {i:00}");
        var service = new StudentService(db);

        var result = await service.GetStudentsAsync(null, null, 99, 5);

        Assert.Equal(2, result.Page);
        Assert.Single(result.Items);
    }

    [Fact]
    public async Task GetStudentsAsync_SortByNameDescending()
    {
        using var db = TestDb.CreateContext();
        var course = TestDb.AddCourse(db);
        TestDb.AddStudent(db, course, "Aarav Sharma");
        TestDb.AddStudent(db, course, "Zoya Khan");
        var service = new StudentService(db);

        var result = await service.GetStudentsAsync(null, "name_desc", 1, 5);

        Assert.Equal("Zoya Khan", result.Items[0].Name);
    }

    [Fact]
    public async Task UpdateStudentAsync_UnknownStudent_ReturnsFalse()
    {
        using var db = TestDb.CreateContext();
        var service = new StudentService(db);

        var updated = await service.UpdateStudentAsync(new Student { StudentId = 999, Name = "Nobody" });

        Assert.False(updated);
    }

    [Fact]
    public async Task UpdateStudentAsync_ChangesFields()
    {
        using var db = TestDb.CreateContext();
        var course = TestDb.AddCourse(db);
        var student = TestDb.AddStudent(db, course);
        var service = new StudentService(db);

        var updated = await service.UpdateStudentAsync(new Student
        {
            StudentId = student.StudentId,
            Name = "  New Name ",
            Age = 30,
            Email = "new@example.com",
            CourseId = course.CourseId
        });

        Assert.True(updated);
        var saved = await db.Students.SingleAsync();
        Assert.Equal("New Name", saved.Name);
        Assert.Equal(30, saved.Age);
    }

    [Fact]
    public async Task DeleteStudentAsync_StudentWithPayments_IsBlocked()
    {
        using var db = TestDb.CreateContext();
        var course = TestDb.AddCourse(db);
        var student = TestDb.AddStudent(db, course);
        TestDb.AddPayment(db, student, 1000m);
        var service = new StudentService(db);

        var (success, error) = await service.DeleteStudentAsync(student.StudentId);

        Assert.False(success);
        Assert.Contains("payment", error, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(1, await db.Students.CountAsync());
    }

    [Fact]
    public async Task DeleteStudentAsync_WithoutPayments_Deletes()
    {
        using var db = TestDb.CreateContext();
        var course = TestDb.AddCourse(db);
        var student = TestDb.AddStudent(db, course);
        var service = new StudentService(db);

        var (success, _) = await service.DeleteStudentAsync(student.StudentId);

        Assert.True(success);
        Assert.Equal(0, await db.Students.CountAsync());
    }

    [Fact]
    public async Task EmailExistsAsync_IgnoresTheStudentBeingEdited()
    {
        using var db = TestDb.CreateContext();
        var course = TestDb.AddCourse(db);
        var student = TestDb.AddStudent(db, course, "Aarav Sharma");
        var service = new StudentService(db);

        Assert.True(await service.EmailExistsAsync("aaravsharma@example.com"));
        Assert.False(await service.EmailExistsAsync("aaravsharma@example.com", student.StudentId));
        Assert.False(await service.EmailExistsAsync("other@example.com"));
    }
}