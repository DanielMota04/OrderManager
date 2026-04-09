using OrderManager.Application.DTOs.Product.Response;

namespace OrderManager.Application.DTOs.OrderItem.Response
{
    public class OrderItemResponseDTO
    {
        public long Id { get; init; }
        public int Quantity { get; init; }
        public decimal UnitPrice { get; init; }
        public ProductResponseDTO Product { get; init; } = null!;
    }
}
