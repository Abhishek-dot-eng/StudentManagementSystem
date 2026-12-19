using System.ComponentModel.DataAnnotations;
using StudentManagement.Web.Models;

namespace StudentManagement.Web.ViewModels;

public class PaymentCreateViewModel
{
    public int StudentId { get; set; }

    // Display-only; refilled by the server on every request
    public string StudentName { get; set; } = string.Empty;
    public string CourseName { get; set; } = string.Empty;
    public decimal TotalFee { get; set; }
    public decimal AlreadyPaid { get; set; }
    public decimal Pending => Math.Max(0, TotalFee - AlreadyPaid);

    [Required(ErrorMessage = "Amount is required.")]
    [Range(typeof(decimal), "0.01", "1000000", ErrorMessage = "Amount must be between 0.01 and 1000000.")]
    public decimal Amount { get; set; }

    [Required]
    [DataType(DataType.Date)]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
    [Display(Name = "Payment Date")]
    public DateTime PaymentDate { get; set; } = DateTime.Today;

    [Display(Name = "Payment Method")]
    public PaymentMethod Method { get; set; }

    [StringLength(200, ErrorMessage = "Notes cannot exceed 200 characters.")]
    public string? Notes { get; set; }
}