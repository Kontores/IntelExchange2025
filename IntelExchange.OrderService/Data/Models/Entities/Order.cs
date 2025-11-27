using IntelExchange.OrderService.Data.Enums;

namespace IntelExchange.OrderService.Data.Models.Entities
{
    public class Order
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public OrderType OrderType { get; set; }
        public OrderDirection Direction { get; set; }
        public OrderStatus Status { get; set; }
        public decimal Price { get; set; }
        public int Volume { get; set; }
        public int AvailableVolume { get => Volume - Matchings.Sum(m => m.Volume); }
        public IEnumerable<OrderMatching> Matchings { get; set; }
    }
}
