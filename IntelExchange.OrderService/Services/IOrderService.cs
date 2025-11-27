using System.Linq.Expressions;
using IntelExchange.OrderService.Data.Models.Entities;

namespace IntelExchange.OrderService.Services
{
    public interface IOrderService
    {
        Task<Order> GetByIdAsync(int id);
        Task<IEnumerable<Order>> GetByConditionAsync(Expression<Func<Order, bool>> condition);
        Task PlaceOrderAsync(Order order);
        Task UpdateOrderAsync(Order order);
        Task CancelOrderAsync(Order order);
    }
}
