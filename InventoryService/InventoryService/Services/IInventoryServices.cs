namespace InventoryService.Services
{
    public interface IInventoryServices
    {
        Task<bool> CheckStockAsync(Dictionary<Guid, int> items);
        Task<bool> ReserveStockAsync(Guid orderId, Dictionary<Guid, int> items);
        Task<bool> ReleaseStockAsync(Guid orderId);
        Task<bool> CommitStockAsync(Guid orderId);
    }
}
