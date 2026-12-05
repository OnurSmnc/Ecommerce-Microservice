using System.Net;
using System.Net.Http.Json;
using OrderService.Application.Interfaces.Services;
using OrderService.Application.Models;

namespace OrderService.Infrastructure.Services
{
    public sealed class BasketServiceClient : IBasketService
    {
        private readonly HttpClient _httpClient;

        public BasketServiceClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<BasketSnapshot?> GetBasketAsync(
            string buyerId,
            CancellationToken cancellationToken)
        {
            using var response = await _httpClient.GetAsync(
                $"api/Basket/{Uri.EscapeDataString(buyerId)}",
                cancellationToken);

            if (response.StatusCode == HttpStatusCode.NotFound)
                return null;

            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<BasketSnapshot>(cancellationToken);
        }
    }
}
