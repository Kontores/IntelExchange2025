using IntelExchange.OrderService.Data.Enums;

namespace IntelExchange.OrderService.Data.Models.Dtos
{
    public record OrderUpdateDto
    {
        public int Id { get; init; }
        public OrderType OrderType { get; init; }
        public OrderStatus Status { get; init; }
        public decimal Price { get; init; }
        public int Volume { get; init; }
    }
}
