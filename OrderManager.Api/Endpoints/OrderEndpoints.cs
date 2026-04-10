using OrderManager.Api.Extensions;
using OrderManager.Application.DTOs.Order.Request;
using OrderManager.Application.DTOs.Order.Response;
using OrderManager.Application.Interfaces.Services;
using OrderManager.Domain.Filters;

namespace OrderManager.Api.Endpoints
{
    public static class OrderEndpoints
    {
        public static IEndpointRouteBuilder MapOrderEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/orders")
                           .WithTags("Orders");

            group.MapGet("/", async ([AsParameters] OrderFilter filter, IOrderService service, CancellationToken ct) =>
            {
                var result = await service.GetAllAsync(filter, ct);
                return result.ToApiResult();
            })
            .WithName("GetAllOrders")
            .Produces<IEnumerable<OrderResponseDTO>>();

            group.MapGet("/{id}", async (long id, IOrderService service, CancellationToken ct) =>
            {
                var result = await service.GetByIdAsync(id, ct);
                return result.ToApiResult();
            })
            .WithName("GetOrderById")
            .Produces<OrderResponseDTO>()
            .Produces(StatusCodes.Status404NotFound);

            group.MapPost("/", async (CreateOrderRequestDTO request, IOrderService service, CancellationToken ct) =>
            {
                var result = await service.CreateAsync(request, ct);
                return result.ToApiResult();
            })
            .WithName("CreateOrder")
            .Produces<OrderResponseDTO>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status404NotFound);

            group.MapPut("/{id}", async (long id, UpdateOrderRequestDTO request, IOrderService service, CancellationToken ct) =>
            {
                var result = await service.UpdateAsync(id, request, ct);
                return result.ToApiResult();
            })
            .WithName("UpdateOrder")
            .Produces<OrderResponseDTO>()
            .Produces(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status404NotFound);

            group.MapPost("/{id}/cancel", async (long id, IOrderService service, CancellationToken ct) =>
            {
                var result = await service.CancelAsync(id, ct);
                return result.ToApiResult();
            })
            .WithName("CancelOrder")
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status404NotFound);

            group.MapPost("/{id}/process", async (long id, IOrderService service, CancellationToken ct) =>
            {
                var result = await service.ProcessAsync(id, ct);
                return result.ToApiResult();
            })
            .WithName("ProcessOrder")
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status404NotFound);

            group.MapPost("/{id}/ship", async (long id, IOrderService service, CancellationToken ct) =>
            {
                var result = await service.ShipAsync(id, ct);
                return result.ToApiResult();
            })
            .WithName("ShipOrder")
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status404NotFound);

            return app;
        }
    }
}
