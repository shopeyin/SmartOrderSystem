using InventoryService.DTOs;
using InventoryService.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace InventoryService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InventoryController : ControllerBase
    {
        private readonly IInventoryServices _inventoryService;

        public InventoryController(IInventoryServices inventoryService)
        {
            _inventoryService = inventoryService;
        }

        // -------------------------------------------------------------
        // 1. Check Stock
        // -------------------------------------------------------------
        [HttpPost("check")]
        public async Task<IActionResult> CheckStock([FromBody] InventoryCheckDto dto)
        {
            var itemsDict = dto.Items.ToDictionary(i => i.ProductId, i => i.Quantity);

            var success = await _inventoryService.CheckStockAsync(itemsDict);

            return Ok(new
            {
                success,
                message = success ? "Stock available." : "Insufficient stock."
            });
        }

        // -------------------------------------------------------------
        // 2. Reserve Stock
        // -------------------------------------------------------------
        [HttpPost("reserve")]
        public async Task<IActionResult> ReserveStock([FromBody] InventoryReserveDto dto)
        {
            var itemsDict = dto.Items.ToDictionary(i => i.ProductId, i => i.Quantity);

            var success = await _inventoryService.ReserveStockAsync(dto.OrderId, itemsDict);

            return Ok(new
            {
                success,
                message = success ? "Stock reserved." : "Reservation failed."
            });
        }

        // -------------------------------------------------------------
        // 3. Release Stock
        // -------------------------------------------------------------
        [HttpPost("release")]
        public async Task<IActionResult> ReleaseStock([FromBody] InventoryReleaseDto dto)
        {
            var success = await _inventoryService.ReleaseStockAsync(dto.OrderId);

            return Ok(new
            {
                success,
                message = success ? "Stock released." : "Release failed."
            });
        }

        // -------------------------------------------------------------
        // 4. Commit Stock
        // -------------------------------------------------------------
        [HttpPost("commit")]
        public async Task<IActionResult> CommitStock([FromBody] InventoryCommitDto dto)
        {
            var success = await _inventoryService.CommitStockAsync(dto.OrderId);

            return Ok(new
            {
                success,
                message = success ? "Stock committed." : "Commit failed."
            });
        }
    }
}
