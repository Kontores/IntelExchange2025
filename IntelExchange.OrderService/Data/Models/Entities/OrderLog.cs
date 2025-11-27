namespace IntelExchange.OrderService.Data.Models.Entities
{
    public class OrderLog
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public DateTimeOffset TimeStamp { get; set; }
        public string Message { get; set; }
    }
}
