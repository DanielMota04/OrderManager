namespace OrderManager.Application.DTOs.Product.Response
{
    public class ProductResponseDTO
    {
        public long Id { get; init; }
        public string Name { get; init; } = string.Empty;
        public decimal Price { get; init; }
    }
}
