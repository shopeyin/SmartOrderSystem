using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OrderService.DTOs;
using OrderService.Models;
using OrderService.Services;

namespace OrderService.Controllers
{
    [Route("api/orders")]
    [ApiController]
    public class OrdersController : ControllerBase
    {

        private readonly IOrderServices _orderService;

        public OrdersController(IOrderServices orderService)
        {
            _orderService = orderService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderDto dto)
        {
            // Map DTO -> Model
            var order = new Order
            {
                CustomerId = dto.CustomerId,
                CustomerName = dto.CustomerName,
                CustomerEmail = dto.CustomerEmail,
                Items = dto.Items.Select(i => new OrderItem
                {
                    Id = Guid.NewGuid(),
                    ProductId = i.ProductId,
                    ProductName = i.ProductName,
                    UnitPrice = i.UnitPrice,
                    Quantity = i.Quantity
                }).ToList()
            };

            var created = await _orderService.CreateOrderAsync(order);

            // Map Model -> Response DTO
            var response = new OrderResponseDto(
                created.Id,
                created.CustomerId,
                created.CustomerName,
                created.CustomerEmail,
                created.Items,
                created.TotalAmount,
                created.Status,
                created.CreatedAt,
                created.UpdatedAt
            );

            return CreatedAtAction(nameof(GetOrderById), new { id = created.Id }, response);
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrderById(Guid id)
        {
            var order = await _orderService.GetOrderAsync(id);
            if (order == null)
                return NotFound();

            var response = new OrderResponseDto(
                order.Id,
                order.CustomerId,
                order.CustomerName,
                order.CustomerEmail,
                order.Items,
                order.TotalAmount,
                order.Status,
                order.CreatedAt,
                order.UpdatedAt
            );

            return Ok(response);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllOrders()
        {
            var orders = await _orderService.GetAllOrdersAsync();

            var response = orders.Select(order => new OrderResponseDto(
                order.Id,
                order.CustomerId,
                order.CustomerName,
                order.CustomerEmail,
                order.Items,
                order.TotalAmount,
                order.Status,
                order.CreatedAt,
                order.UpdatedAt
            )).ToList();

            return Ok(response);
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateOrder(Guid id, [FromBody] Order order)
        {
            if (id != order.Id)
                return BadRequest("ID mismatch");

            await _orderService.UpdateOrderAsync(order);

            return NoContent();
        }


        [HttpGet("health")]
        public IActionResult Health()
        {
            return Ok(new { status = "Order Service is up" });
        }
    }
}
