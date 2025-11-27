using IntelExchange.OrderService.Data.Models.Entities;

namespace IntelExchange.OrderService.Services
{
    public interface IOrderMatchingService
    {
        Task MatchOrderAsync(Order order);
    }
}
