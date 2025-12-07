using InventoryService.Models;

namespace InventoryService.Repositories
{
    public interface IStockReservationRepository
    {
        Task<StockReservation> CreateAsync(StockReservation reservation);
        Task<List<StockReservation>> GetByOrderIdAsync(Guid orderId);
        Task DeleteAsync(StockReservation reservation);
    }
}
