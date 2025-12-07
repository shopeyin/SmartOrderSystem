using OrderService.DTOs.Payment;

namespace OrderService.Clients
{
    public class PaymentClient : IPaymentClient
    {
        private readonly HttpClient _httpClient;

        public PaymentClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<PaymentResponseDto?> ProcessPaymentAsync(PaymentRequestDto dto)
        {
            var response = await _httpClient.PostAsJsonAsync("payment/process", dto);

            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadFromJsonAsync<PaymentResponseDto>();
        }
    }
}
