using OrderService.DTOs.Inventory;

namespace OrderService.Clients
{
    public class InventoryClient : IInventoryClient
    {
        private readonly HttpClient _httpClient;

        public InventoryClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<bool> CheckStockAsync(InventoryCheckDto dto)
        {
            var response = await _httpClient.PostAsJsonAsync("inventory/check", dto);
            if (!response.IsSuccessStatusCode) return false;

            var result = await response.Content.ReadFromJsonAsync<InventoryResponseDto>();
            return result?.Success ?? false;
        }


        public async Task<bool> ReserveStockAsync(InventoryReserveDto dto)
        {
            var response = await _httpClient.PostAsJsonAsync("inventory/reserve", dto);
            if (!response.IsSuccessStatusCode) return false;

            var result = await response.Content.ReadFromJsonAsync<InventoryResponseDto>();
            return result?.Success ?? false;
        }


    }
}
