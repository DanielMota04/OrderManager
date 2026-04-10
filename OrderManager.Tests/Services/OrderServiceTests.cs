using OrderManager.Application.DTOs.Order.Request;
using OrderManager.Application.DTOs.OrderItem.Request;
using OrderManager.Application.Errors;
using OrderManager.Application.Services;
using OrderManager.Domain.Entities;
using OrderManager.Domain.Filters;
using OrderManager.Domain.Interfaces.Repositories;

namespace OrderManager.Tests.Services;

public class OrderServiceTests
{
    private readonly IOrderRepository _orderRepository;
    private readonly IBuyerRepository _buyerRepository;
    private readonly IProductRepository _productRepository;
    private readonly IValidator<CreateOrderRequestDTO> _createValidator;
    private readonly IValidator<UpdateOrderRequestDTO> _updateValidator;
    private readonly OrderService _service;

    public OrderServiceTests()
    {
        _orderRepository = Substitute.For<IOrderRepository>();
        _buyerRepository = Substitute.For<IBuyerRepository>();
        _productRepository = Substitute.For<IProductRepository>();
        _createValidator = Substitute.For<IValidator<CreateOrderRequestDTO>>();
        _updateValidator = Substitute.For<IValidator<UpdateOrderRequestDTO>>();
        _service = new OrderService(
            _orderRepository,
            _buyerRepository,
            _productRepository,
            _createValidator,
            _updateValidator);
    }

    private static Buyer CreateBuyer() => Buyer.Create("João", "joao@email.com");
    private static Product CreateProduct(string name = "Notebook", decimal price = 100m) =>
        Product.Create(name, price);
    private static Order CreateOrder()
    {
        var buyer = CreateBuyer();
        var items = new List<OrderItem> { OrderItem.Create(CreateProduct(), 1) };
        return Order.Create(buyer, items);
    }


    [Fact]
    public async Task GetByIdAsync_ExistingId_ReturnsOrder()
    {
        var order = CreateOrder();
        _orderRepository.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns(order);

        var result = await _service.GetByIdAsync(1);

        result.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task GetByIdAsync_NonExistingId_ReturnsNotFoundError()
    {
        _orderRepository.GetByIdAsync(99, Arg.Any<CancellationToken>()).Returns((Order?)null);

        var result = await _service.GetByIdAsync(99);

        result.IsFailed.Should().BeTrue();
        result.Errors.First().Should().BeOfType<NotFoundError>();
        result.Errors.First().Message.Should().Be("Pedido não encontrado.");
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllOrders()
    {
        var orders = new List<Order> { CreateOrder(), CreateOrder() };
        _orderRepository.GetAllAsync(Arg.Any<OrderFilter>(), Arg.Any<CancellationToken>()).Returns(orders);

        var result = await _service.GetAllAsync(new OrderFilter());

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().HaveCount(2);
    }

    [Fact]
    public async Task CreateAsync_ValidRequest_ReturnsSuccess()
    {
        var buyer = CreateBuyer();
        var product = CreateProduct();
        var request = new CreateOrderRequestDTO
        {
            BuyerId = 1,
            Items = [new CreateOrderItemRequestDTO { ProductId = 1, Quantity = 2 }]
        };
        _createValidator.ValidateAsync(Arg.Any<CreateOrderRequestDTO>(), Arg.Any<CancellationToken>())
            .Returns(new ValidationResult());
        _buyerRepository.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns(buyer);
        _productRepository.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns(product);

        var result = await _service.CreateAsync(request);

        result.IsSuccess.Should().BeTrue();
        await _orderRepository.Received(1).AddAsync(Arg.Any<Order>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CreateAsync_InvalidRequest_ReturnsValidationError()
    {
        var request = new CreateOrderRequestDTO { BuyerId = 0, Items = [] };
        var failures = new[] { new ValidationFailure("BuyerId", "O pedido deve ter um comprador.") };
        _createValidator.ValidateAsync(Arg.Any<CreateOrderRequestDTO>(), Arg.Any<CancellationToken>())
            .Returns(new ValidationResult(failures));

        var result = await _service.CreateAsync(request);

        result.IsFailed.Should().BeTrue();
        result.Errors.First().Should().BeOfType<ValidationError>();
        await _orderRepository.DidNotReceive().AddAsync(Arg.Any<Order>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CreateAsync_BuyerNotFound_ReturnsNotFoundError()
    {
        var request = new CreateOrderRequestDTO
        {
            BuyerId = 99,
            Items = [new CreateOrderItemRequestDTO { ProductId = 1, Quantity = 1 }]
        };
        _createValidator.ValidateAsync(Arg.Any<CreateOrderRequestDTO>(), Arg.Any<CancellationToken>())
            .Returns(new ValidationResult());
        _buyerRepository.GetByIdAsync(99, Arg.Any<CancellationToken>()).Returns((Buyer?)null);

        var result = await _service.CreateAsync(request);

        result.IsFailed.Should().BeTrue();
        result.Errors.First().Should().BeOfType<NotFoundError>();
        result.Errors.First().Message.Should().Be("Comprador não encontrado.");
    }

    [Fact]
    public async Task CreateAsync_ProductNotFound_ReturnsNotFoundError()
    {
        var request = new CreateOrderRequestDTO
        {
            BuyerId = 1,
            Items = [new CreateOrderItemRequestDTO { ProductId = 99, Quantity = 1 }]
        };
        _createValidator.ValidateAsync(Arg.Any<CreateOrderRequestDTO>(), Arg.Any<CancellationToken>())
            .Returns(new ValidationResult());
        _buyerRepository.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns(CreateBuyer());
        _productRepository.GetByIdAsync(99, Arg.Any<CancellationToken>()).Returns((Product?)null);

        var result = await _service.CreateAsync(request);

        result.IsFailed.Should().BeTrue();
        result.Errors.First().Should().BeOfType<NotFoundError>();
        result.Errors.First().Message.Should().Be("Produto não encontrado.");
    }

    [Fact]
    public async Task UpdateAsync_ValidRequest_ReturnsSuccess()
    {
        var order = CreateOrder();
        var product = CreateProduct("Teclado", 80m);
        var request = new UpdateOrderRequestDTO
        {
            Items = [new CreateOrderItemRequestDTO { ProductId = 2, Quantity = 1 }]
        };
        _updateValidator.ValidateAsync(Arg.Any<UpdateOrderRequestDTO>(), Arg.Any<CancellationToken>())
            .Returns(new ValidationResult());
        _orderRepository.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns(order);
        _productRepository.GetByIdAsync(2, Arg.Any<CancellationToken>()).Returns(product);

        var result = await _service.UpdateAsync(1, request);

        result.IsSuccess.Should().BeTrue();
        await _orderRepository.Received(1).UpdateAsync(order, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task UpdateAsync_InvalidRequest_ReturnsValidationError()
    {
        var request = new UpdateOrderRequestDTO { Items = [] };
        var failures = new[] { new ValidationFailure("Items", "O pedido deve ter pelo menos um item.") };
        _updateValidator.ValidateAsync(Arg.Any<UpdateOrderRequestDTO>(), Arg.Any<CancellationToken>())
            .Returns(new ValidationResult(failures));

        var result = await _service.UpdateAsync(1, request);

        result.IsFailed.Should().BeTrue();
        result.Errors.First().Should().BeOfType<ValidationError>();
    }

    [Fact]
    public async Task UpdateAsync_NonExistingId_ReturnsNotFoundError()
    {
        var request = new UpdateOrderRequestDTO
        {
            Items = [new CreateOrderItemRequestDTO { ProductId = 1, Quantity = 1 }]
        };
        _updateValidator.ValidateAsync(Arg.Any<UpdateOrderRequestDTO>(), Arg.Any<CancellationToken>())
            .Returns(new ValidationResult());
        _orderRepository.GetByIdAsync(99, Arg.Any<CancellationToken>()).Returns((Order?)null);

        var result = await _service.UpdateAsync(99, request);

        result.IsFailed.Should().BeTrue();
        result.Errors.First().Should().BeOfType<NotFoundError>();
    }

    [Fact]
    public async Task UpdateAsync_ProductNotFound_ReturnsNotFoundError()
    {
        var order = CreateOrder();
        var request = new UpdateOrderRequestDTO
        {
            Items = [new CreateOrderItemRequestDTO { ProductId = 99, Quantity = 1 }]
        };
        _updateValidator.ValidateAsync(Arg.Any<UpdateOrderRequestDTO>(), Arg.Any<CancellationToken>())
            .Returns(new ValidationResult());
        _orderRepository.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns(order);
        _productRepository.GetByIdAsync(99, Arg.Any<CancellationToken>()).Returns((Product?)null);

        var result = await _service.UpdateAsync(1, request);

        result.IsFailed.Should().BeTrue();
        result.Errors.First().Should().BeOfType<NotFoundError>();
        result.Errors.First().Message.Should().Be("Produto não encontrado.");
    }

    [Fact]
    public async Task CancelAsync_ExistingOrder_ReturnsSuccess()
    {
        var order = CreateOrder();
        _orderRepository.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns(order);

        var result = await _service.CancelAsync(1);

        result.IsSuccess.Should().BeTrue();
        await _orderRepository.Received(1).UpdateAsync(order, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CancelAsync_NonExistingId_ReturnsNotFoundError()
    {
        _orderRepository.GetByIdAsync(99, Arg.Any<CancellationToken>()).Returns((Order?)null);

        var result = await _service.CancelAsync(99);

        result.IsFailed.Should().BeTrue();
        result.Errors.First().Should().BeOfType<NotFoundError>();
    }

    [Fact]
    public async Task ProcessAsync_ExistingOrder_ReturnsSuccess()
    {
        var order = CreateOrder();
        _orderRepository.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns(order);

        var result = await _service.ProcessAsync(1);

        result.IsSuccess.Should().BeTrue();
        await _orderRepository.Received(1).UpdateAsync(order, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ProcessAsync_NonExistingId_ReturnsNotFoundError()
    {
        _orderRepository.GetByIdAsync(99, Arg.Any<CancellationToken>()).Returns((Order?)null);

        var result = await _service.ProcessAsync(99);

        result.IsFailed.Should().BeTrue();
        result.Errors.First().Should().BeOfType<NotFoundError>();
    }

    [Fact]
    public async Task ShipAsync_ProcessedOrder_ReturnsSuccess()
    {
        var order = CreateOrder();
        order.Process();
        _orderRepository.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns(order);

        var result = await _service.ShipAsync(1);

        result.IsSuccess.Should().BeTrue();
        await _orderRepository.Received(1).UpdateAsync(order, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ShipAsync_NonExistingId_ReturnsNotFoundError()
    {
        _orderRepository.GetByIdAsync(99, Arg.Any<CancellationToken>()).Returns((Order?)null);

        var result = await _service.ShipAsync(99);

        result.IsFailed.Should().BeTrue();
        result.Errors.First().Should().BeOfType<NotFoundError>();
    }
}
