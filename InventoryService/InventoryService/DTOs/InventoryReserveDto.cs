namespace InventoryService.DTOs
{
    public record InventoryReserveDto(
    Guid OrderId,
    List<InventoryReserveItemDto> Items
    );

    public record InventoryReserveItemDto(
        Guid ProductId,
        int Quantity
    );
}
