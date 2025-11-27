using System.Linq.Expressions;
using IntelExchange.OrderService.Data.Models.Entities;
using IntelExchange.OrderService.Data.Repository;
using IntelExchange.OrderService.Data.Enums;
using System.Data;

namespace IntelExchange.OrderService.Services
{
    public class OrderService(IOrderRepository orderRepository, IOrderMatchingService orderMatchingService) : IOrderService
    {

        public Task CancelOrderAsync(Order order)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<Order>> GetByConditionAsync(Expression<Func<Order, bool>> condition)
        {
            throw new NotImplementedException();
        }

        public Task<Order> GetByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task PlaceOrderAsync(Order order)
        {
            throw new NotImplementedException();
        }

        public async Task UpdateOrderAsync(Order order)
        {
            if (order.OrderType == OrderType.Stop)
            {
                var counterOrders = await GetByConditionAsync(o =>
                o.OrderType == OrderType.Limit
                && o.Direction != order.Direction
                && o.Price == order.Price);

                if (counterOrders.Any())
                {
                    order.OrderType = OrderType.Market;
                }
            }


            if (order.OrderType == OrderType.Market)
            {
                await MatchOrderAsync(order);
                order.Status = OrderStatus.Executed;
            }


            await orderRepository.UpdateAsync(order);
        }

        private async Task MatchOrderAsync(Order order)
        {
            var counterOrders = await GetByConditionAsync(
                o =>
                o.Status == OrderStatus.Active
                && o.OrderType == OrderType.Limit
                && o.Direction != order.Direction             
                );
            
            var orderedCounterOrders = order.Direction == OrderDirection.Long 
                ? counterOrders.OrderBy(o => o.Price).OrderBy(o => o.Id)
                : counterOrders.OrderByDescending(o => o.Price).OrderBy(o => o.Id);

            var sufficientcounterOrders = new List<Order>();

            foreach (var o in orderedCounterOrders) { 
                sufficientcounterOrders.Add(o);
                if (sufficientcounterOrders.Sum(o => o.AvailableVolume) >= order.AvailableVolume)
                {
                    break;
                }
                    
            }


        }
    }
}
