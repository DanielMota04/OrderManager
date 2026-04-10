using OrderManager.Domain.Entities;
using OrderManager.Domain.Exceptions;

namespace OrderManager.Tests.Domain;

public class ProductTests
{
    [Fact]
    public void Create_ValidData_ReturnsProduct()
    {
        var product = Product.Create("Notebook", 2500m);

        product.Name.Should().Be("Notebook");
        product.Price.Should().Be(2500m);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_EmptyName_ThrowsDomainException(string name)
    {
        var act = () => Product.Create(name, 100m);

        act.Should().Throw<DomainException>().WithMessage("O produto deve ter um nome.");
    }

    [Fact]
    public void Create_NullName_ThrowsDomainException()
    {
        var act = () => Product.Create(null!, 100m);

        act.Should().Throw<DomainException>().WithMessage("O produto deve ter um nome.");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Create_ZeroOrNegativePrice_ThrowsDomainException(decimal price)
    {
        var act = () => Product.Create("Notebook", price);

        act.Should().Throw<DomainException>().WithMessage("O preço do produto deve ser maior que zero.");
    }

    [Fact]
    public void UpdateName_ValidName_UpdatesName()
    {
        var product = Product.Create("Notebook", 100m);

        product.UpdateName("Tablet");

        product.Name.Should().Be("Tablet");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void UpdateName_EmptyName_ThrowsDomainException(string name)
    {
        var product = Product.Create("Notebook", 100m);

        var act = () => product.UpdateName(name);

        act.Should().Throw<DomainException>().WithMessage("O produto deve ter um nome.");
    }

    [Fact]
    public void UpdateName_NullName_ThrowsDomainException()
    {
        var product = Product.Create("Notebook", 100m);

        var act = () => product.UpdateName(null!);

        act.Should().Throw<DomainException>().WithMessage("O produto deve ter um nome.");
    }

    [Fact]
    public void UpdatePrice_ValidPrice_UpdatesPrice()
    {
        var product = Product.Create("Notebook", 100m);

        product.UpdatePrice(200m);

        product.Price.Should().Be(200m);
    }

    [Theory]
    [InlineData(0)]
    public void UpdatePrice_InvalidPrice_ThrowsDomainException(decimal price)
    {
        var product = Product.Create("Notebook", 100m);

        var act = () => product.UpdatePrice(price);

        act.Should().Throw<DomainException>().WithMessage("O preço do produto deve ser maior que zero.");
    }
}
