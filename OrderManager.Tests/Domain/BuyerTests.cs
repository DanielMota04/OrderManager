using OrderManager.Domain.Entities;
using OrderManager.Domain.Exceptions;

namespace OrderManager.Tests.Domain;

public class BuyerTests
{
    [Fact]
    public void Create_ValidData_ReturnsBuyer()
    {
        var buyer = Buyer.Create("João", "joao@email.com");

        buyer.Name.Should().Be("João");
        buyer.Email.Should().Be("joao@email.com");
        buyer.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_EmptyName_ThrowsDomainException(string name)
    {
        var act = () => Buyer.Create(name, "joao@email.com");

        act.Should().Throw<DomainException>().WithMessage("O comprador deve ter um nome.");
    }

    [Fact]
    public void Create_NullName_ThrowsDomainException()
    {
        var act = () => Buyer.Create(null!, "joao@email.com");

        act.Should().Throw<DomainException>().WithMessage("O comprador deve ter um nome.");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_EmptyEmail_ThrowsDomainException(string email)
    {
        var act = () => Buyer.Create("João", email);

        act.Should().Throw<DomainException>().WithMessage("O comprador deve ter um e-mail.");
    }

    [Fact]
    public void Create_NullEmail_ThrowsDomainException()
    {
        var act = () => Buyer.Create("João", null!);

        act.Should().Throw<DomainException>().WithMessage("O comprador deve ter um e-mail.");
    }
}
