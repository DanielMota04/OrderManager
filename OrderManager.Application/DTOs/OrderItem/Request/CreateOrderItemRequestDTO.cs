namespace OrderManager.Application.DTOs.OrderItem.Request
{
    public class CreateOrderItemRequestDTO
    {
        public long ProductId { get; init; }
        public int Quantity { get; init; }
    }
}
