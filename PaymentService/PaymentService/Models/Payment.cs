namespace PaymentService.Models
{
    public class Payment
    {
        public Guid Id { get; set; }

        // Order this payment belongs to (from OrderService)
        public Guid OrderId { get; set; }

        public decimal Amount { get; set; }

        public PaymentStatus Status { get; set; }

        // For simulation / logging
        public string? Reference { get; set; }  // e.g. "PAY-2025-0001"
        public string? FailureReason { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
