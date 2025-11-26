using SchoolManagementSystem.Application.Models;

namespace SchoolManagementSystem.Application.Interfaces;

public record PaymentRequest
{
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "USD";
    public string Description { get; set; } = string.Empty;
    public string StudentId { get; set; } = string.Empty;
    public string PaymentMethod { get; set; } = string.Empty;
    public Dictionary<string, string>? Metadata { get; set; }
}

public record PaymentResult
{
    public bool Success { get; set; }
    public string? PaymentId { get; set; }
    public string? ClientSecret { get; set; }
    public string? ErrorMessage { get; set; }
    public DateTime? PaymentDate { get; set; }
}

public interface IPaymentService
{
    Task<PaymentResult> CreatePaymentIntentAsync(PaymentRequest request);
    Task<PaymentResult> ConfirmPaymentAsync(string paymentIntentId);
    Task<PaymentResult> RefundPaymentAsync(string paymentIntentId);
    Task<Result> VerifyPaymentAsync(string paymentIntentId);
}

public interface IFeeService
{
    Task<Result<decimal>> CalculateTuitionFeeAsync(int studentId, int semester);
    Task<Result> GenerateFeeInvoiceAsync(int studentId, int semester);
    Task<Result> ProcessFeePaymentAsync(int studentId, decimal amount, string paymentMethod);
    Task<Result<decimal>> GetOutstandingBalanceAsync(int studentId);
}