using PaymentService.Models;

namespace PaymentService.DTOs
{
    public record ProcessPaymentRequestDto(
    Guid OrderId,
    decimal Amount,
    string PaymentMethod
);
    public record ProcessPaymentResponseDto(
    bool Success,
    PaymentStatus Status,
    string Message,
    string? Reference
);
}
