namespace InventoryService.DTOs
{
    public record InventoryCheckDto(
        List<InventoryCheckItemDto> Items
);

    public record InventoryCheckItemDto(
        Guid ProductId,
        int Quantity
    );
}
