using Microsoft.EntityFrameworkCore;
using StudentManagement.Web.Data;
using StudentManagement.Web.Models;
using StudentManagement.Web.ViewModels;

namespace StudentManagement.Web.Services;

public class FeeService : IFeeService
{
    private readonly StudentDbContext _context;

    public FeeService(StudentDbContext context)
    {
        _context = context;
    }

    private IQueryable<FeeSummaryViewModel> SummaryQuery() =>
        _context.Students
            .AsNoTracking()
            .Select(s => new FeeSummaryViewModel
            {
                StudentId = s.StudentId,
                StudentName = s.Name,
                CourseName = s.Course!.Name,
                TotalFee = s.Course!.Fee,
                TotalPaid = s.Payments.Sum(p => p.Amount)
            });

    public async Task<FeeListViewModel> GetFeeListAsync(string? search, string? status)
    {
        var query = SummaryQuery();

        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim();
            query = query.Where(x => x.StudentName.Contains(search) || x.CourseName.Contains(search));
        }

        query = status switch
        {
            "Paid"    => query.Where(x => x.TotalPaid >= x.TotalFee),
            "Partial" => query.Where(x => x.TotalPaid > 0 && x.TotalPaid < x.TotalFee),
            "Unpaid"  => query.Where(x => x.TotalPaid == 0 && x.TotalFee > 0),
            _         => query
        };

        var students = await query.OrderBy(x => x.StudentName).ToListAsync();

        decimal totalFees = await _context.Students.SumAsync(s => (decimal?)s.Course!.Fee) ?? 0;
        decimal collected = await _context.Payments.SumAsync(p => (decimal?)p.Amount) ?? 0;

        return new FeeListViewModel
        {
            Students = students,
            Search = search,
            Status = status,
            TotalFees = totalFees,
            TotalCollected = collected
        };
    }

    public async Task<StudentFeeDetailsViewModel?> GetStudentFeeDetailsAsync(int studentId)
    {
        var summary = await SummaryQuery().FirstOrDefaultAsync(x => x.StudentId == studentId);
        if (summary == null) return null;

        var payments = await _context.Payments
            .AsNoTracking()
            .Where(p => p.StudentId == studentId)
            .OrderByDescending(p => p.PaymentDate)
            .ThenByDescending(p => p.PaymentId)
            .Select(p => new PaymentItemViewModel
            {
                PaymentId = p.PaymentId,
                Amount = p.Amount,
                PaymentDate = p.PaymentDate,
                Method = p.Method.ToString(),
                Notes = p.Notes
            })
            .ToListAsync();

        return new StudentFeeDetailsViewModel { Summary = summary, Payments = payments };
    }

    public async Task<PaymentCreateViewModel?> GetPaymentFormAsync(int studentId)
    {
        var model = new PaymentCreateViewModel { StudentId = studentId };
        if (!await FillPaymentSummaryAsync(model)) return null;

        model.Amount = model.Pending;
        return model;
    }

    public async Task<bool> FillPaymentSummaryAsync(PaymentCreateViewModel model)
    {
        var summary = await SummaryQuery().FirstOrDefaultAsync(x => x.StudentId == model.StudentId);
        if (summary == null) return false;

        model.StudentName = summary.StudentName;
        model.CourseName = summary.CourseName;
        model.TotalFee = summary.TotalFee;
        model.AlreadyPaid = summary.TotalPaid;
        return true;
    }

    public async Task<(bool Success, string? Error)> AddPaymentAsync(PaymentCreateViewModel model)
    {
        var summary = await SummaryQuery().FirstOrDefaultAsync(x => x.StudentId == model.StudentId);
        if (summary == null) return (false, "Student not found.");

        if (model.Amount > summary.Pending)
            return (false, $"Amount exceeds the pending fee of ₹{summary.Pending:N2}.");

        _context.Payments.Add(new Payment
        {
            StudentId = model.StudentId,
            Amount = model.Amount,
            PaymentDate = model.PaymentDate.Date,
            Method = model.Method,
            Notes = string.IsNullOrWhiteSpace(model.Notes) ? null : model.Notes.Trim()
        });

        await _context.SaveChangesAsync();
        return (true, null);
    }

    public async Task<int?> DeletePaymentAsync(int paymentId)
    {
        var payment = await _context.Payments.FindAsync(paymentId);
        if (payment == null) return null;

        int studentId = payment.StudentId;
        _context.Payments.Remove(payment);
        await _context.SaveChangesAsync();
        return studentId;
    }
}