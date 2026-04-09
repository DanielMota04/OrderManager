using OrderManager.Application.DTOs.Buyer.Response;
using OrderManager.Application.DTOs.OrderItem.Response;

namespace OrderManager.Application.DTOs.Order.Response
{
    public class OrderResponseDTO
    {
        public long Id { get; init; }
        public string Status { get; init; } = string.Empty;
        public decimal Total { get; init; }
        public BuyerResponseDTO Buyer { get; init; } = null!;
        public IEnumerable<OrderItemResponseDTO> Items { get; init; } = [];
        public DateTime CreatedAt { get; init; }
        public DateTime? UpdatedAt { get; init; }
    }
}
