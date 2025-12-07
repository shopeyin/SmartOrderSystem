using PaymentService.DTOs;
using PaymentService.Models;
using PaymentService.Repositories;
using SmartOrderSystem.Shared.Events;
using SmartOrderSystem.Shared.Messaging;

namespace PaymentService.Services
{
    public class PaymentServices : IPaymentServices
    {
        private readonly IPaymentRepository _repository;
        private readonly IMessagePublisher _publisher;
        public PaymentServices(IPaymentRepository repository, IMessagePublisher publisher)
        {
            _repository = repository;
            _publisher = publisher;
        }

        public async Task<ProcessPaymentResponseDto> ProcessPaymentAsync(ProcessPaymentRequestDto dto)
        {
            Console.WriteLine("[PaymentServices] About to publish event...");
            // Simulate payment gateway decision
            var random = new Random();
            bool approved = random.Next(1, 100) > 20; // 80% chance of success
            //bool approved = random.Next(1, 100) < 20; // 80% chance of failure

            var payment = new Payment
            {
                Id = Guid.NewGuid(),
                OrderId = dto.OrderId,
                Amount = dto.Amount,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                Status = approved ? PaymentStatus.Succeeded : PaymentStatus.Failed,
                Reference = approved ? $"PAY-{Guid.NewGuid()}" : null,
                FailureReason = approved ? null : "Payment was declined by the bank."
            };



            if (approved)
            {
                await _repository.CreateAsync(payment);
                Console.WriteLine("[PaymentServices] About to publish OrderPaidEvent...");
                _publisher.Publish(
                    new OrderPaidEvent(dto.OrderId, dto.Amount, DateTime.UtcNow),
                    "order.paid"
                );

                return new ProcessPaymentResponseDto(true, PaymentStatus.Succeeded, "Payment successful.", payment.Reference);
            }
            else
            {
                await _repository.CreateAsync(payment);
                Console.WriteLine("[PaymentServices] About to publish OrderFailedEvent...");
                _publisher.Publish(
                    new OrderFailedEvent(dto.OrderId, "Payment declined", DateTime.UtcNow),
                    "order.failed"
                );

                return new ProcessPaymentResponseDto(false, PaymentStatus.Failed, "Payment failed.", null);
            }
        }
    }
}
