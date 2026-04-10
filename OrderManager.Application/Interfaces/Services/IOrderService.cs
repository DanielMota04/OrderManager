using FluentResults;
using OrderManager.Application.DTOs.Order.Request;
using OrderManager.Application.DTOs.Order.Response;
using OrderManager.Domain.Filters;

namespace OrderManager.Application.Interfaces.Services
{
    public interface IOrderService
    {
        Task<Result<OrderResponseDTO>> GetByIdAsync(long id, CancellationToken cancellationToken = default);
        Task<Result<IEnumerable<OrderResponseDTO>>> GetAllAsync(OrderFilter filter, CancellationToken cancellationToken = default);
        Task<Result<OrderResponseDTO>> CreateAsync(CreateOrderRequestDTO request, CancellationToken cancellationToken = default);
        Task<Result<OrderResponseDTO>> UpdateAsync(long id, UpdateOrderRequestDTO request, CancellationToken cancellationToken = default);
        Task<Result> CancelAsync(long id, CancellationToken cancellationToken = default);
        Task<Result> ProcessAsync(long id, CancellationToken cancellationToken = default);
        Task<Result> ShipAsync(long id, CancellationToken cancellationToken = default);
    }
}
