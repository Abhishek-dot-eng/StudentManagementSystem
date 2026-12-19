namespace StudentManagement.Web.ViewModels;

public class FeeListViewModel
{
    public List<FeeSummaryViewModel> Students { get; set; } = new();
    public string? Search { get; set; }
    public string? Status { get; set; }
    public decimal TotalFees { get; set; }
    public decimal TotalCollected { get; set; }
    public decimal TotalPending => Math.Max(0, TotalFees - TotalCollected);
}