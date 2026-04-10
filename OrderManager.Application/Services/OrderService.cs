using FluentResults;
using FluentValidation;
using OrderManager.Application.DTOs.Order.Request;
using OrderManager.Application.DTOs.Order.Response;
using OrderManager.Application.Errors;
using OrderManager.Application.Interfaces.Services;
using OrderManager.Application.Mappers;
using OrderManager.Domain.Entities;
using OrderManager.Domain.Filters;
using OrderManager.Domain.Interfaces.Repositories;

namespace OrderManager.Application.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IBuyerRepository _buyerRepository;
        private readonly IProductRepository _productRepository;
        private readonly IValidator<CreateOrderRequestDTO> _createValidator;
        private readonly IValidator<UpdateOrderRequestDTO> _updateValidator;

        public OrderService(
            IOrderRepository orderRepository,
            IBuyerRepository buyerRepository,
            IProductRepository productRepository,
            IValidator<CreateOrderRequestDTO> createValidator,
            IValidator<UpdateOrderRequestDTO> updateValidator)
        {
            _orderRepository = orderRepository;
            _buyerRepository = buyerRepository;
            _productRepository = productRepository;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
        }

        public async Task<Result<OrderResponseDTO>> GetByIdAsync(long id, CancellationToken cancellationToken = default)
        {
            var order = await _orderRepository.GetByIdAsync(id, cancellationToken);

            if (order is null)
                return Result.Fail(new NotFoundError("Pedido não encontrado."));

            return Result.Ok(OrderMapper.ToResponse(order));
        }

        public async Task<Result<IEnumerable<OrderResponseDTO>>> GetAllAsync(OrderFilter filter, CancellationToken cancellationToken = default)
        {
            var orders = await _orderRepository.GetAllAsync(filter, cancellationToken);
            return Result.Ok(orders.Select(OrderMapper.ToResponse));
        }

        public async Task<Result<OrderResponseDTO>> CreateAsync(CreateOrderRequestDTO request, CancellationToken cancellationToken = default)
        {
            var validation = await _createValidator.ValidateAsync(request, cancellationToken);

            if (!validation.IsValid)
                return Result.Fail(validation.Errors.Select(e => new ValidationError(e.ErrorMessage)));

            var buyer = await _buyerRepository.GetByIdAsync(request.BuyerId, cancellationToken);

            if (buyer is null)
                return Result.Fail(new NotFoundError("Comprador não encontrado."));

            var items = new List<OrderItem>();

            foreach (var itemRequest in request.Items)
            {
                var product = await _productRepository.GetByIdAsync(itemRequest.ProductId, cancellationToken);

                if (product is null)
                    return Result.Fail(new NotFoundError("Produto não encontrado."));

                items.Add(OrderItem.Create(product, itemRequest.Quantity));
            }

            var order = Order.Create(buyer, items);
            await _orderRepository.AddAsync(order, cancellationToken);

            return Result.Ok(OrderMapper.ToResponse(order));
        }

        public async Task<Result<OrderResponseDTO>> UpdateAsync(long id, UpdateOrderRequestDTO request, CancellationToken cancellationToken = default)
        {
            var validation = await _updateValidator.ValidateAsync(request, cancellationToken);

            if (!validation.IsValid)
                return Result.Fail(validation.Errors.Select(e => new ValidationError(e.ErrorMessage)));

            var order = await _orderRepository.GetByIdAsync(id, cancellationToken);

            if (order is null)
                return Result.Fail(new NotFoundError("Pedido não encontrado."));

            var items = new List<OrderItem>();

            foreach (var itemRequest in request.Items)
            {
                var product = await _productRepository.GetByIdAsync(itemRequest.ProductId, cancellationToken);

                if (product is null)
                    return Result.Fail(new NotFoundError("Produto não encontrado."));

                items.Add(OrderItem.Create(product, itemRequest.Quantity));
            }

            order.UpdateItems(items);
            await _orderRepository.UpdateAsync(order, cancellationToken);

            return Result.Ok(OrderMapper.ToResponse(order));
        }

        public async Task<Result> CancelAsync(long id, CancellationToken cancellationToken = default)
        {
            var order = await _orderRepository.GetByIdAsync(id, cancellationToken);

            if (order is null)
                return Result.Fail(new NotFoundError("Pedido não encontrado."));

            order.Cancel();
            await _orderRepository.UpdateAsync(order, cancellationToken);

            return Result.Ok();
        }

        public async Task<Result> ProcessAsync(long id, CancellationToken cancellationToken = default)
        {
            var order = await _orderRepository.GetByIdAsync(id, cancellationToken);

            if (order is null)
                return Result.Fail(new NotFoundError("Pedido não encontrado."));

            order.Process();
            await _orderRepository.UpdateAsync(order, cancellationToken);

            return Result.Ok();
        }

        public async Task<Result> ShipAsync(long id, CancellationToken cancellationToken = default)
        {
            var order = await _orderRepository.GetByIdAsync(id, cancellationToken);

            if (order is null)
                return Result.Fail(new NotFoundError("Pedido não encontrado."));

            order.Ship();
            await _orderRepository.UpdateAsync(order, cancellationToken);

            return Result.Ok();
        }
    }
}
