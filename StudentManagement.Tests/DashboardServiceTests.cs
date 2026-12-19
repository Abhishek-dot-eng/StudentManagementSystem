using StudentManagement.Web.Services;

namespace StudentManagement.Tests;

public class DashboardServiceTests
{
    [Fact]
    public async Task GetDashboardAsync_ComputesLiveStatistics()
    {
        using var db = TestDb.CreateContext();
        var a = TestDb.AddCourse(db, "Course A", 10000m);
        var b = TestDb.AddCourse(db, "Course B", 20000m);
        var s1 = TestDb.AddStudent(db, a, "Student One");
        var s2 = TestDb.AddStudent(db, a, "Student Two");
        var s3 = TestDb.AddStudent(db, b, "Student Three");
        TestDb.AddPayment(db, s1, 10000m);   // fully paid
        TestDb.AddPayment(db, s2, 2000m);    // partial
        var service = new DashboardService(db);

        var dashboard = await service.GetDashboardAsync();

        Assert.Equal(3, dashboard.TotalStudents);
        Assert.Equal(2, dashboard.TotalCourses);
        Assert.Equal(40000m, dashboard.TotalFees);
        Assert.Equal(12000m, dashboard.TotalCollected);
        Assert.Equal(28000m, dashboard.TotalPending);
        Assert.Equal(2, dashboard.StudentsWithPendingFees);
        Assert.Equal(30, dashboard.CollectionRate);
        Assert.Equal("Student Three", dashboard.RecentStudents[0].Name);
        Assert.Equal("Course A", dashboard.TopCourses[0].Name);
        Assert.Equal(2, dashboard.TopCourses[0].StudentCount);
    }

    [Fact]
    public async Task GetDashboardAsync_EmptyDatabase_ReturnsZeros()
    {
        using var db = TestDb.CreateContext();
        var service = new DashboardService(db);

        var dashboard = await service.GetDashboardAsync();

        Assert.Equal(0, dashboard.TotalStudents);
        Assert.Equal(0m, dashboard.TotalCollected);
        Assert.Equal(0, dashboard.CollectionRate);
        Assert.Empty(dashboard.RecentStudents);
    }
}