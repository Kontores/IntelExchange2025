using System.Linq.Expressions;
using IntelExchange.OrderService.Data.Models.Entities;

namespace IntelExchange.OrderService.Data.Repository
{
    public interface IOrderRepository
    {
        Task<Order> GetByIdAsync(int id);
        Task<IEnumerable<Order>> GetByConditionAsync(Expression condition);
        Task AddAsync(Order order);
        Task UpdateAsync(Order order);
    }
}
