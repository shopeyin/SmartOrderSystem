using OrderService.DTOs.Inventory;

namespace OrderService.Clients
{
    public interface IInventoryClient
    {
        Task<bool> CheckStockAsync(InventoryCheckDto dto);
        Task<bool> ReserveStockAsync(InventoryReserveDto dto);
    }

}
