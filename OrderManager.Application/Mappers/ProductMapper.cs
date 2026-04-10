using OrderManager.Application.DTOs.Product.Response;
using OrderManager.Domain.Entities;

namespace OrderManager.Application.Mappers
{
    public static class ProductMapper
    {
        public static ProductResponseDTO ToResponse(Product product) => new()
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price
        };
    }
}
