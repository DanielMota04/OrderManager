using FluentResults;
using OrderManager.Application.DTOs.Order.Request;
using OrderManager.Application.DTOs.Order.Response;

namespace OrderManager.Application.Interfaces.Services
{
    public interface IOrderService
    {
        Task<Result<OrderResponseDTO>> GetOrderByIdAsync(long id, CancellationToken cancellationToken = default);
        Task<Result<IEnumerable<OrderResponseDTO>>> GetAllOrdersAsync(CancellationToken cancellationToken = default);
        Task<Result<OrderResponseDTO>> CreateAsync(CreateOrderRequestDTO request, CancellationToken cancellationToken = default);
        Task<Result<OrderResponseDTO>> UpdateAsync(long id, UpdateOrderRequestDTO request, CancellationToken cancellationToken = default);
        Task<Result> CancelAsync(long id, CancellationToken cancellationToken = default);
    }
}
