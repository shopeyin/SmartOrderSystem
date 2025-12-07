using InventoryService.Models;
using InventoryService.Repositories;

namespace InventoryService.Services
{
    public class InventoryServices : IInventoryServices
    {
        private readonly IProductRepository _productRepository;
        private readonly IStockReservationRepository _reservationRepository;

        public InventoryServices(
            IProductRepository productRepository,
            IStockReservationRepository reservationRepository)
        {
            _productRepository = productRepository;
            _reservationRepository = reservationRepository;
        }

        // -------------------------------------------------------------
        // 1. Check stock availability
        // -------------------------------------------------------------
        public async Task<bool> CheckStockAsync(Dictionary<Guid, int> items)
        {
            foreach (var item in items)
            {
                var product = await _productRepository.GetByIdAsync(item.Key);
                if (product == null)
                    return false;

                if (product.AvailableStock < item.Value)
                    return false;
            }

            return true;
        }

        // -------------------------------------------------------------
        // 2. Reserve stock for an order
        // -------------------------------------------------------------
        public async Task<bool> ReserveStockAsync(Guid orderId, Dictionary<Guid, int> items)
        {
            // Check stock first
            if (!await CheckStockAsync(items))
                return false;

            foreach (var item in items)
            {
                var product = await _productRepository.GetByIdAsync(item.Key);
                if (product == null)
                    return false;

                // Update stock
                product.AvailableStock -= item.Value;
                product.ReservedStock += item.Value;

                await _productRepository.UpdateAsync(product);

                // Record the reservation
                var reservation = new StockReservation
                {
                    Id = Guid.NewGuid(),
                    OrderId = orderId,
                    ProductId = item.Key,
                    Quantity = item.Value,
                    ReservedAt = DateTime.UtcNow
                };

                await _reservationRepository.CreateAsync(reservation);
            }

            return true;
        }

        // -------------------------------------------------------------
        // 3. Release stock when payment fails
        // -------------------------------------------------------------
        public async Task<bool> ReleaseStockAsync(Guid orderId)
        {
            var reservations = await _reservationRepository.GetByOrderIdAsync(orderId);
            if (!reservations.Any())
                return false;

            foreach (var res in reservations)
            {
                var product = await _productRepository.GetByIdAsync(res.ProductId);
                if (product == null)
                    return false;

                // Reverse the reservation
                product.AvailableStock += res.Quantity;
                product.ReservedStock -= res.Quantity;

                await _productRepository.UpdateAsync(product);
                Console.WriteLine($"ReleaseStockAsync called for OrderId:{orderId}-----------------------");
                await _reservationRepository.DeleteAsync(res);
            }

            return true;
        }

        // -------------------------------------------------------------
        // 4. Commit stock AFTER payment succeeds
        // -------------------------------------------------------------
        public async Task<bool> CommitStockAsync(Guid orderId)
        {
            var reservations = await _reservationRepository.GetByOrderIdAsync(orderId);
            if (!reservations.Any())
                return false;

            foreach (var res in reservations)
            {
                var product = await _productRepository.GetByIdAsync(res.ProductId);
                if (product == null)
                    return false;

                // Deduct reserved stock
                product.ReservedStock -= res.Quantity;

                await _productRepository.UpdateAsync(product);
                Console.WriteLine($"CommitStockAsync called for OrderId:{orderId}-----------------------");
                // Remove the reservation
                await _reservationRepository.DeleteAsync(res);
            }

            return true;
        }
    }
}
