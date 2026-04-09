using FluentResults;
using OrderManager.Application.DTOs.Buyer.Request;
using OrderManager.Application.DTOs.Buyer.Response;

namespace OrderManager.Application.Interfaces.Services
{
    public interface IBuyerService
    {
        Task<Result<BuyerResponseDTO>> GetByIdAsync(long id, CancellationToken cancellationToken = default);
        Task<Result<IEnumerable<BuyerResponseDTO>>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<Result<BuyerResponseDTO>> CreateAsync(CreateBuyerRequestDTO request, CancellationToken cancellationToken = default);
    }
}
