using StudentManagement.Web.ViewModels;

namespace StudentManagement.Web.Services;

public interface IFeeService
{
    Task<FeeListViewModel> GetFeeListAsync(string? search, string? status);
    Task<StudentFeeDetailsViewModel?> GetStudentFeeDetailsAsync(int studentId);
    Task<PaymentCreateViewModel?> GetPaymentFormAsync(int studentId);
    Task<bool> FillPaymentSummaryAsync(PaymentCreateViewModel model);
    Task<(bool Success, string? Error)> AddPaymentAsync(PaymentCreateViewModel model);
    Task<int?> DeletePaymentAsync(int paymentId);
}