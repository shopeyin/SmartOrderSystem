using InventoryService.Data;
using InventoryService.Models;
using Microsoft.EntityFrameworkCore;

namespace InventoryService.Repositories
{
    public class StockReservationRepository : IStockReservationRepository
    {
        private readonly InventoryDbContext _context;

        public StockReservationRepository(InventoryDbContext context)
        {
            _context = context;
        }

        public async Task<StockReservation> CreateAsync(StockReservation reservation)
        {
            _context.StockReservations.Add(reservation);
            await _context.SaveChangesAsync();
            return reservation;
        }

        public async Task<List<StockReservation>> GetByOrderIdAsync(Guid orderId)
        {
            return await _context.StockReservations
                                 .Where(sr => sr.OrderId == orderId)
                                 .ToListAsync();
        }

        public async Task DeleteAsync(StockReservation reservation)
        {
            _context.StockReservations.Remove(reservation);
            await _context.SaveChangesAsync();
        }
    }
}
