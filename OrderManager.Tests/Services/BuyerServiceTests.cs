using OrderManager.Application.DTOs.Buyer.Request;
using OrderManager.Application.Errors;
using OrderManager.Application.Services;
using OrderManager.Domain.Entities;
using OrderManager.Domain.Interfaces.Repositories;

namespace OrderManager.Tests.Services;

public class BuyerServiceTests
{
    private readonly IBuyerRepository _repository;
    private readonly IValidator<CreateBuyerRequestDTO> _validator;
    private readonly BuyerService _service;

    public BuyerServiceTests()
    {
        _repository = Substitute.For<IBuyerRepository>();
        _validator = Substitute.For<IValidator<CreateBuyerRequestDTO>>();
        _service = new BuyerService(_repository, _validator);
    }

    [Fact]
    public async Task CreateAsync_ValidRequest_ReturnsSuccess()
    {
        var request = new CreateBuyerRequestDTO { Name = "João", Email = "joao@email.com" };
        _validator.ValidateAsync(Arg.Any<CreateBuyerRequestDTO>(), Arg.Any<CancellationToken>())
            .Returns(new ValidationResult());

        var result = await _service.CreateAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Name.Should().Be("João");
        result.Value.Email.Should().Be("joao@email.com");
        await _repository.Received(1).AddAsync(Arg.Any<Buyer>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CreateAsync_InvalidRequest_ReturnsValidationError()
    {
        var request = new CreateBuyerRequestDTO { Name = "", Email = "" };
        var failures = new[] { new ValidationFailure("Name", "O comprador deve ter um nome.") };
        _validator.ValidateAsync(Arg.Any<CreateBuyerRequestDTO>(), Arg.Any<CancellationToken>())
            .Returns(new ValidationResult(failures));

        var result = await _service.CreateAsync(request);

        result.IsFailed.Should().BeTrue();
        result.Errors.Should().ContainSingle(e => e.Message == "O comprador deve ter um nome.");
        result.Errors.First().Should().BeOfType<ValidationError>();
        await _repository.DidNotReceive().AddAsync(Arg.Any<Buyer>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllBuyers()
    {
        var buyers = new List<Buyer>
        {
            Buyer.Create("João", "joao@email.com"),
            Buyer.Create("Maria", "maria@email.com")
        };
        _repository.GetAllAsync(Arg.Any<CancellationToken>()).Returns(buyers);

        var result = await _service.GetAllAsync();

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetByIdAsync_ExistingId_ReturnsBuyer()
    {
        var buyer = Buyer.Create("João", "joao@email.com");
        _repository.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns(buyer);

        var result = await _service.GetByIdAsync(1);

        result.IsSuccess.Should().BeTrue();
        result.Value.Name.Should().Be("João");
    }

    [Fact]
    public async Task GetByIdAsync_NonExistingId_ReturnsNotFoundError()
    {
        _repository.GetByIdAsync(99, Arg.Any<CancellationToken>()).Returns((Buyer?)null);

        var result = await _service.GetByIdAsync(99);

        result.IsFailed.Should().BeTrue();
        result.Errors.First().Should().BeOfType<NotFoundError>();
        result.Errors.First().Message.Should().Be("Comprador não encontrado.");
    }
}
