using FluentResults;
using OrderManager.Application.DTOs.Product.Request;
using OrderManager.Application.DTOs.Product.Response;

namespace OrderManager.Application.Interfaces.Services
{
    public interface IProductService
    {
        Task<Result<ProductResponseDTO>> GetByIdAsync(long id, CancellationToken cancellationToken = default);
        Task<Result<IEnumerable<ProductResponseDTO>>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<Result<ProductResponseDTO>> CreateAsync(CreateProductRequestDTO request, CancellationToken cancellationToken = default);
        Task<Result<ProductResponseDTO>> UpdateAsync(long id, UpdateProductRequestDTO request, CancellationToken cancellationToken = default);
    }
}
