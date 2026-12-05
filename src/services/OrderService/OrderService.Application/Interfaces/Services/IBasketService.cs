using OrderService.Application.Models;

namespace OrderService.Application.Interfaces.Services
{
    public interface IBasketService
    {
        Task<BasketSnapshot?> GetBasketAsync(string buyerId, CancellationToken cancellationToken);
    }
}
