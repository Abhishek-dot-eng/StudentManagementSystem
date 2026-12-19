using Microsoft.EntityFrameworkCore;
using StudentManagement.Web.Services;

namespace StudentManagement.Tests;

public class CourseServiceTests
{
    [Fact]
    public async Task GetCoursesAsync_ReportsStudentCount()
    {
        using var db = TestDb.CreateContext();
        var cs = TestDb.AddCourse(db, "Computer Science");
        TestDb.AddCourse(db, "Data Science");
        TestDb.AddStudent(db, cs, "Aarav Sharma");
        TestDb.AddStudent(db, cs, "Diya Patel");
        var service = new CourseService(db);

        var courses = await service.GetCoursesAsync(null);

        Assert.Equal(2, courses.Count);
        Assert.Equal(2, courses.Single(c => c.Name == "Computer Science").StudentCount);
        Assert.Equal(0, courses.Single(c => c.Name == "Data Science").StudentCount);
    }

    [Fact]
    public async Task NameExistsAsync_CanExcludeTheCourseBeingEdited()
    {
        using var db = TestDb.CreateContext();
        var course = TestDb.AddCourse(db, "Computer Science");
        var service = new CourseService(db);

        Assert.True(await service.NameExistsAsync("Computer Science"));
        Assert.False(await service.NameExistsAsync("Computer Science", course.CourseId));
        Assert.False(await service.NameExistsAsync("Cyber Security"));
    }

    [Fact]
    public async Task DeleteAsync_CourseWithStudents_IsBlocked()
    {
        using var db = TestDb.CreateContext();
        var course = TestDb.AddCourse(db);
        TestDb.AddStudent(db, course);
        var service = new CourseService(db);

        var (success, error) = await service.DeleteAsync(course.CourseId);

        Assert.False(success);
        Assert.NotNull(error);
        Assert.Equal(1, await db.Courses.CountAsync());
    }

    [Fact]
    public async Task DeleteAsync_EmptyCourse_Deletes()
    {
        using var db = TestDb.CreateContext();
        var course = TestDb.AddCourse(db);
        var service = new CourseService(db);

        var (success, _) = await service.DeleteAsync(course.CourseId);

        Assert.True(success);
        Assert.Equal(0, await db.Courses.CountAsync());
    }
}