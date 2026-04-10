using OrderManager.Api.Extensions;
using OrderManager.Application.DTOs.Product.Request;
using OrderManager.Application.DTOs.Product.Response;
using OrderManager.Application.Interfaces.Services;

namespace OrderManager.Api.Endpoints
{
    public static class ProductEndpoints
    {
        public static IEndpointRouteBuilder MapProductEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/products")
                           .WithTags("Products");

            group.MapGet("/", async (IProductService service, CancellationToken ct) =>
            {
                var result = await service.GetAllAsync(ct);
                return result.ToApiResult();
            })
            .WithName("GetAllProducts")
            .Produces<IEnumerable<ProductResponseDTO>>();

            group.MapGet("/{id}", async (long id, IProductService service, CancellationToken ct) =>
            {
                var result = await service.GetByIdAsync(id, ct);
                return result.ToApiResult();
            })
            .WithName("GetProductById")
            .Produces<ProductResponseDTO>()
            .Produces(StatusCodes.Status404NotFound);

            group.MapPost("/", async (CreateProductRequestDTO request, IProductService service, CancellationToken ct) =>
            {
                var result = await service.CreateAsync(request, ct);
                return result.ToApiResult();
            })
            .WithName("CreateProduct")
            .Produces<ProductResponseDTO>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status409Conflict);

            group.MapPut("/{id}", async (long id, UpdateProductRequestDTO request, IProductService service, CancellationToken ct) =>
            {
                var result = await service.UpdateAsync(id, request, ct);
                return result.ToApiResult();
            })
            .WithName("UpdateProduct")
            .Produces<ProductResponseDTO>()
            .Produces(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status404NotFound);

            return app;
        }
    }
}
