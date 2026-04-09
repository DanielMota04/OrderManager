using OrderManager.Application.DTOs.OrderItem.Request;

namespace OrderManager.Application.DTOs.Order.Request
{
    public class UpdateOrderRequestDTO
    {
        public IEnumerable<CreateOrderItemRequestDTO> Items { get; init; } = [];
    }
}
