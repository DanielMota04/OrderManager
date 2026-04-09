using OrderManager.Application.DTOs.OrderItem.Request;

namespace OrderManager.Application.DTOs.Order.Request
{
    public class CreateOrderRequestDTO
    {
        public long BuyerId { get; init; }
        public IEnumerable<CreateOrderItemRequestDTO> Items { get; init; } = [];
    }
}
