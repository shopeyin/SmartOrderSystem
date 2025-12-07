
using OrderService.DTOs.Payment;

namespace OrderService.Clients
{
    public interface IPaymentClient
    {
        Task<PaymentResponseDto?> ProcessPaymentAsync(PaymentRequestDto dto);
    }
}
