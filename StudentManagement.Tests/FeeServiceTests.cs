using Microsoft.EntityFrameworkCore;
using StudentManagement.Web.Models;
using StudentManagement.Web.Services;
using StudentManagement.Web.ViewModels;

namespace StudentManagement.Tests;

public class FeeServiceTests
{
    private static PaymentCreateViewModel NewPayment(int studentId, decimal amount) => new()
    {
        StudentId = studentId,
        Amount = amount,
        PaymentDate = DateTime.Today,
        Method = PaymentMethod.UPI
    };

    [Fact]
    public async Task AddPaymentAsync_ValidAmount_IsSaved()
    {
        using var db = TestDb.CreateContext();
        var course = TestDb.AddCourse(db, fee: 10000m);
        var student = TestDb.AddStudent(db, course);
        var service = new FeeService(db);

        var (success, error) = await service.AddPaymentAsync(NewPayment(student.StudentId, 4000m));

        Assert.True(success);
        Assert.Null(error);
        Assert.Equal(4000m, await db.Payments.SumAsync(p => p.Amount));
    }

    [Fact]
    public async Task AddPaymentAsync_MoreThanPending_IsRejected()
    {
        using var db = TestDb.CreateContext();
        var course = TestDb.AddCourse(db, fee: 10000m);
        var student = TestDb.AddStudent(db, course);
        TestDb.AddPayment(db, student, 4000m);
        var service = new FeeService(db);

        var (success, error) = await service.AddPaymentAsync(NewPayment(student.StudentId, 7000m));

        Assert.False(success);
        Assert.Contains("exceeds", error);
        Assert.Equal(1, await db.Payments.CountAsync());
    }

    [Fact]
    public async Task AddPaymentAsync_UnknownStudent_Fails()
    {
        using var db = TestDb.CreateContext();
        var service = new FeeService(db);

        var (success, _) = await service.AddPaymentAsync(NewPayment(999, 100m));

        Assert.False(success);
    }

    [Fact]
    public async Task GetStudentFeeDetailsAsync_CalculatesPendingAndStatus()
    {
        using var db = TestDb.CreateContext();
        var course = TestDb.AddCourse(db, fee: 10000m);
        var student = TestDb.AddStudent(db, course);
        TestDb.AddPayment(db, student, 4000m);
        var service = new FeeService(db);

        var details = await service.GetStudentFeeDetailsAsync(student.StudentId);

        Assert.NotNull(details);
        Assert.Equal(10000m, details!.Summary.TotalFee);
        Assert.Equal(4000m, details.Summary.TotalPaid);
        Assert.Equal(6000m, details.Summary.Pending);
        Assert.Equal("Partial", details.Summary.Status);
        Assert.Single(details.Payments);
    }

    [Fact]
    public async Task GetFeeListAsync_TotalsAndStatusFilter()
    {
        using var db = TestDb.CreateContext();
        var course = TestDb.AddCourse(db, fee: 10000m);
        var paid = TestDb.AddStudent(db, course, "Aarav Sharma");
        TestDb.AddStudent(db, course, "Diya Patel");
        TestDb.AddPayment(db, paid, 10000m);
        var service = new FeeService(db);

        var all = await service.GetFeeListAsync(null, null);
        var onlyPaid = await service.GetFeeListAsync(null, "Paid");
        var onlyUnpaid = await service.GetFeeListAsync(null, "Unpaid");

        Assert.Equal(20000m, all.TotalFees);
        Assert.Equal(10000m, all.TotalCollected);
        Assert.Equal(10000m, all.TotalPending);
        Assert.Equal("Aarav Sharma", Assert.Single(onlyPaid.Students).StudentName);
        Assert.Equal("Diya Patel", Assert.Single(onlyUnpaid.Students).StudentName);
    }

    [Fact]
    public async Task DeletePaymentAsync_ReturnsStudentId_OrNullIfMissing()
    {
        using var db = TestDb.CreateContext();
        var course = TestDb.AddCourse(db);
        var student = TestDb.AddStudent(db, course);
        var payment = TestDb.AddPayment(db, student, 500m);
        var service = new FeeService(db);

        Assert.Null(await service.DeletePaymentAsync(999));
        Assert.Equal(student.StudentId, await service.DeletePaymentAsync(payment.PaymentId));
        Assert.Equal(0, await db.Payments.CountAsync());
    }
}