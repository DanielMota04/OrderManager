namespace OrderManager.Application.DTOs.Product.Request
{
    public class CreateProductRequestDTO
    {
        public string Name { get; init; } = string.Empty;
        public decimal Price { get; init; }
    }
}
