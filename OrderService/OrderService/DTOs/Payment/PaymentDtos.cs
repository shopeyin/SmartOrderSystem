namespace OrderService.DTOs.Payment
{
    public record PaymentRequestDto(
    Guid OrderId,
    decimal Amount,
    string PaymentMethod
);


    public record PaymentResponseDto(
        bool Success,
        int Status,
        string Message,
        string? Reference
    );
}
