
using OrderService.Models;
using System.ComponentModel.DataAnnotations;

namespace OrderService.DTOs
{

    public record CreateOrderDto(
    [Required]
    Guid CustomerId,

    [Required, MinLength(2)]
    string CustomerName,

     [Required, EmailAddress]
    string CustomerEmail,

    [Required, MinLength(1, ErrorMessage = "Order must contain at least one item.")]
    List<CreateOrderItemDto> Items
  );


    public record CreateOrderItemDto(
    [Required]
    Guid ProductId,

    [Required, MinLength(2)]
    string ProductName,

    [Range(0.01, double.MaxValue, ErrorMessage = "Unit price must be greater than 0.")]
    decimal UnitPrice,

    [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1.")]
    int Quantity
);


    public record OrderResponseDto(
        Guid Id,
        Guid CustomerId,
        string CustomerName,
        string CustomerEmail,
        List<OrderItem> Items,
        decimal TotalAmount,
        OrderStatus Status,
        DateTime CreatedAt,
        DateTime UpdatedAt
    );

}
