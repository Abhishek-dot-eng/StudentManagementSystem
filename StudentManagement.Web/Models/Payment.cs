namespace StudentManagement.Web.Models;

public enum PaymentMethod
{
    Cash,
    Card,
    UPI,
    BankTransfer
}

public class Payment
{
    public int PaymentId { get; set; }

    public int StudentId { get; set; }
    public Student? Student { get; set; }

    public decimal Amount { get; set; }
    public DateTime PaymentDate { get; set; }
    public PaymentMethod Method { get; set; }
    public string? Notes { get; set; }
}