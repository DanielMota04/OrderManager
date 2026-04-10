using OrderManager.Application.DTOs.Product.Request;
using OrderManager.Application.Errors;
using OrderManager.Application.Services;
using OrderManager.Domain.Entities;
using OrderManager.Domain.Interfaces.Repositories;

namespace OrderManager.Tests.Services;

public class ProductServiceTests
{
    private readonly IProductRepository _repository;
    private readonly IValidator<CreateProductRequestDTO> _createValidator;
    private readonly IValidator<UpdateProductRequestDTO> _updateValidator;
    private readonly ProductService _service;

    public ProductServiceTests()
    {
        _repository = Substitute.For<IProductRepository>();
        _createValidator = Substitute.For<IValidator<CreateProductRequestDTO>>();
        _updateValidator = Substitute.For<IValidator<UpdateProductRequestDTO>>();
        _service = new ProductService(_repository, _createValidator, _updateValidator);
    }

    [Fact]
    public async Task CreateAsync_ValidRequest_ReturnsSuccess()
    {
        var request = new CreateProductRequestDTO { Name = "Notebook", Price = 2500m };
        _createValidator.ValidateAsync(Arg.Any<CreateProductRequestDTO>(), Arg.Any<CancellationToken>())
            .Returns(new ValidationResult());

        var result = await _service.CreateAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Name.Should().Be("Notebook");
        result.Value.Price.Should().Be(2500m);
        await _repository.Received(1).AddAsync(Arg.Any<Product>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CreateAsync_InvalidRequest_ReturnsValidationError()
    {
        var request = new CreateProductRequestDTO { Name = "", Price = 0 };
        var failures = new[] { new ValidationFailure("Price", "O preço do produto deve ser maior que zero.") };
        _createValidator.ValidateAsync(Arg.Any<CreateProductRequestDTO>(), Arg.Any<CancellationToken>())
            .Returns(new ValidationResult(failures));

        var result = await _service.CreateAsync(request);

        result.IsFailed.Should().BeTrue();
        result.Errors.First().Should().BeOfType<ValidationError>();
        await _repository.DidNotReceive().AddAsync(Arg.Any<Product>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllProducts()
    {
        var products = new List<Product>
        {
            Product.Create("Notebook", 2500m),
            Product.Create("Mouse", 80m)
        };
        _repository.GetAllAsync(Arg.Any<CancellationToken>()).Returns(products);

        var result = await _service.GetAllAsync();

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetByIdAsync_ExistingId_ReturnsProduct()
    {
        var product = Product.Create("Notebook", 2500m);
        _repository.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns(product);

        var result = await _service.GetByIdAsync(1);

        result.IsSuccess.Should().BeTrue();
        result.Value.Name.Should().Be("Notebook");
    }

    [Fact]
    public async Task GetByIdAsync_NonExistingId_ReturnsNotFoundError()
    {
        _repository.GetByIdAsync(99, Arg.Any<CancellationToken>()).Returns((Product?)null);

        var result = await _service.GetByIdAsync(99);

        result.IsFailed.Should().BeTrue();
        result.Errors.First().Should().BeOfType<NotFoundError>();
        result.Errors.First().Message.Should().Be("Produto não encontrado.");
    }

    [Fact]
    public async Task UpdateAsync_ValidRequest_UpdatesAndReturnsProduct()
    {
        var product = Product.Create("Notebook", 2500m);
        var request = new UpdateProductRequestDTO { Name = "Macbook", Price = 3000m };
        _updateValidator.ValidateAsync(Arg.Any<UpdateProductRequestDTO>(), Arg.Any<CancellationToken>())
            .Returns(new ValidationResult());
        _repository.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns(product);

        var result = await _service.UpdateAsync(1, request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Name.Should().Be("Macbook");
        result.Value.Price.Should().Be(3000m);
        await _repository.Received(1).UpdateAsync(product, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task UpdateAsync_InvalidRequest_ReturnsValidationError()
    {
        var request = new UpdateProductRequestDTO { Price = -1m };
        var failures = new[] { new ValidationFailure("Price", "O preço do produto deve ser maior que zero.") };
        _updateValidator.ValidateAsync(Arg.Any<UpdateProductRequestDTO>(), Arg.Any<CancellationToken>())
            .Returns(new ValidationResult(failures));

        var result = await _service.UpdateAsync(1, request);

        result.IsFailed.Should().BeTrue();
        result.Errors.First().Should().BeOfType<ValidationError>();
        await _repository.DidNotReceive().UpdateAsync(Arg.Any<Product>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task UpdateAsync_NonExistingId_ReturnsNotFoundError()
    {
        var request = new UpdateProductRequestDTO { Name = "Macbook" };
        _updateValidator.ValidateAsync(Arg.Any<UpdateProductRequestDTO>(), Arg.Any<CancellationToken>())
            .Returns(new ValidationResult());
        _repository.GetByIdAsync(99, Arg.Any<CancellationToken>()).Returns((Product?)null);

        var result = await _service.UpdateAsync(99, request);

        result.IsFailed.Should().BeTrue();
        result.Errors.First().Should().BeOfType<NotFoundError>();
    }

    [Fact]
    public async Task UpdateAsync_OnlyName_DoesNotChangePrice()
    {
        var product = Product.Create("Notebook", 2500m);
        var request = new UpdateProductRequestDTO { Name = "Macbook" };
        _updateValidator.ValidateAsync(Arg.Any<UpdateProductRequestDTO>(), Arg.Any<CancellationToken>())
            .Returns(new ValidationResult());
        _repository.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns(product);

        var result = await _service.UpdateAsync(1, request);

        result.Value.Name.Should().Be("Macbook");
        result.Value.Price.Should().Be(2500m);
    }
}
