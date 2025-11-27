namespace IntelExchange.OrderService.Data.Models.Entities
{
    public class OrderMatching
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public int CounterOrderId { get; set; }
        public decimal Price { get; set; }
        public int Volume { get; set; }
        public DateTimeOffset TimeStamp { get; set; }

        public Order Order { get; set; }
        public Order CounterOrder { get; set; }
    }
}
