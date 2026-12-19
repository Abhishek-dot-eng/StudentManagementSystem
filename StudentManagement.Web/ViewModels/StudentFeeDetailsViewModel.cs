namespace StudentManagement.Web.ViewModels;

public class PaymentItemViewModel
{
    public int PaymentId { get; set; }
    public decimal Amount { get; set; }
    public DateTime PaymentDate { get; set; }
    public string Method { get; set; } = string.Empty;
    public string? Notes { get; set; }
}

public class StudentFeeDetailsViewModel
{
    public FeeSummaryViewModel Summary { get; set; } = new();
    public List<PaymentItemViewModel> Payments { get; set; } = new();
}