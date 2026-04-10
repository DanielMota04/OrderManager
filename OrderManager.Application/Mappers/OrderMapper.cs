using OrderManager.Application.DTOs.Buyer.Response;
using OrderManager.Application.DTOs.Order.Response;
using OrderManager.Application.DTOs.OrderItem.Response;
using OrderManager.Application.DTOs.Product.Response;
using OrderManager.Domain.Entities;

namespace OrderManager.Application.Mappers
{
    public static class OrderMapper
    {
        public static OrderResponseDTO ToResponse(Order order) => new()
        {
            Id = order.Id,
            Status = order.Status.ToString(),
            Total = order.Total,
            CreatedAt = order.CreatedAt,
            UpdatedAt = order.UpdatedAt,
            Buyer = new BuyerResponseDTO
            {
                Id = order.Buyer.Id,
                Name = order.Buyer.Name,
                Email = order.Buyer.Email
            },
            Items = order.Items.Select(i => new OrderItemResponseDTO
            {
                Id = i.Id,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice,
                Product = new ProductResponseDTO
                {
                    Id = i.Product.Id,
                    Name = i.Product.Name,
                    Price = i.Product.Price
                }
            })
        };
    }
}
