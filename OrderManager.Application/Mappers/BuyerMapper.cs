using OrderManager.Application.DTOs.Buyer.Response;
using OrderManager.Domain.Entities;

namespace OrderManager.Application.Mappers
{
    public static class BuyerMapper
    {
        public static BuyerResponseDTO ToResponse(Buyer buyer) => new()
        {
            Id = buyer.Id,
            Name = buyer.Name,
            Email = buyer.Email
        };
    }
}
