using PaymentService.DTOs;

namespace PaymentService.Services
{
    public interface IPaymentServices
    {
        Task<ProcessPaymentResponseDto> ProcessPaymentAsync(ProcessPaymentRequestDto dto);
    }
}
