using OrderManager.Api.Extensions;
using OrderManager.Application.DTOs.Buyer.Request;
using OrderManager.Application.DTOs.Buyer.Response;
using OrderManager.Application.Interfaces.Services;

namespace OrderManager.Api.Endpoints
{
    public static class BuyerEndpoints
    {
        public static IEndpointRouteBuilder MapBuyerEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/buyers")
                           .WithTags("Buyers");

            group.MapGet("/", async (IBuyerService service, CancellationToken ct) =>
            {
                var result = await service.GetAllAsync(ct);
                return result.ToApiResult();
            })
            .WithName("GetAllBuyers")
            .Produces<IEnumerable<BuyerResponseDTO>>();

            group.MapGet("/{id}", async (long id, IBuyerService service, CancellationToken ct) =>
            {
                var result = await service.GetByIdAsync(id, ct);
                return result.ToApiResult();
            })
            .WithName("GetBuyerById")
            .Produces<BuyerResponseDTO>()
            .Produces(StatusCodes.Status404NotFound);

            group.MapPost("/", async (CreateBuyerRequestDTO request, IBuyerService service, CancellationToken ct) =>
            {
                var result = await service.CreateAsync(request, ct);
                return result.ToApiResult();
            })
            .WithName("CreateBuyer")
            .Produces<BuyerResponseDTO>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status400BadRequest);

            return app;
        }
    }
}
