using OrderService.Models;

namespace OrderService.Services
{
    public interface IOrderServices
    {
        Task<Order> CreateOrderAsync(Order order);
        Task<Order?> GetOrderAsync(Guid id);
        Task<List<Order>> GetAllOrdersAsync();
        Task UpdateOrderAsync(Order order);
    }
}
