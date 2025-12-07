namespace OrderService.Models
{
    public enum OrderStatus
    {
        Pending,
        StockReserved,
        PaymentConfirmed,
        Paid,
        Shipped,
        Failed,
        Cancelled
    }
}
