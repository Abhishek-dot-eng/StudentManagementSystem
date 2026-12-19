namespace StudentManagement.Web.ViewModels;

public class FeeSummaryViewModel
{
    public int StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public string CourseName { get; set; } = string.Empty;
    public decimal TotalFee { get; set; }
    public decimal TotalPaid { get; set; }

    public decimal Pending => Math.Max(0, TotalFee - TotalPaid);

    public string Status =>
        TotalPaid >= TotalFee ? "Paid" :
        TotalPaid > 0 ? "Partial" : "Unpaid";
}