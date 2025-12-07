using OrderService.Clients;
using OrderService.DTOs.Inventory;
using OrderService.DTOs.Payment;
using OrderService.Models;
using OrderService.Repositories;

namespace OrderService.Services
{
    public class OrderServices : IOrderServices
    {
        private readonly IOrderRepository _repository;
        private readonly IInventoryClient _inventoryClient;
        private readonly IPaymentClient _paymentClient;
        public OrderServices(IOrderRepository repository, IInventoryClient inventoryClient, IPaymentClient paymentClient)
        {
            _repository = repository;
            _inventoryClient = inventoryClient;
            _paymentClient = paymentClient;
        }

        public async Task<Order> CreateOrderAsync(Order order)
        {
            // -------------------------------------------
            // STEP 1: Prepare inventory check
            // -------------------------------------------
            var checkDto = new InventoryCheckDto(
                order.Items.Select(i => new InventoryCheckItemDto(i.ProductId, i.Quantity)).ToList()
            );

            // STEP 2: Check stock
            if (!await _inventoryClient.CheckStockAsync(checkDto))
                throw new Exception("Insufficient stock for one or more items.");

            // STEP 3: Reserve stock
            var reserveOrderId = order.Id == Guid.Empty ? Guid.NewGuid() : order.Id;
            order.Id = reserveOrderId;

            var reserveDto = new InventoryReserveDto(
                reserveOrderId,
                order.Items.Select(i => new InventoryReserveItemDto(i.ProductId, i.Quantity)).ToList()
            );

            if (!await _inventoryClient.ReserveStockAsync(reserveDto))
                throw new Exception("Failed to reserve stock.");

            // -------------------------------------------
            // STEP 4: Calculate total amount
            // -------------------------------------------
            order.TotalAmount = order.Items.Sum(i => i.UnitPrice * i.Quantity);

            // -------------------------------------------
            // STEP 5: Process payment
            // -------------------------------------------
            var paymentDto = new PaymentRequestDto(
                order.Id,
                order.TotalAmount,
                "card" // default for now
            );

            var paymentResult = await _paymentClient.ProcessPaymentAsync(paymentDto);

            if (paymentResult == null)
                throw new Exception("Payment service error.");

            if (!paymentResult.Success)
            {
                order.Status = OrderStatus.Failed;
                await _repository.CreateAsync(order); // save failed order
                throw new Exception("Payment failed: " + paymentResult.Message);
            }

            // -------------------------------------------
            // STEP 6: Save successful order
            // -------------------------------------------
            order.Status = OrderStatus.Paid;

            order.CreatedAt = DateTime.UtcNow;
            order.UpdatedAt = DateTime.UtcNow;

            foreach (var item in order.Items)
                item.Id = Guid.NewGuid();

            return await _repository.CreateAsync(order);
        }




        public async Task<Order?> GetOrderAsync(Guid id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<List<Order>> GetAllOrdersAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task UpdateOrderAsync(Order order)
        {
            order.UpdatedAt = DateTime.UtcNow;
            await _repository.UpdateAsync(order);
        }
    }
}
