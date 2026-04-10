using OrderManager.Domain.Entities;
using OrderManager.Domain.Exceptions;

namespace OrderManager.Tests.Domain;

public class OrderItemTests
{
    [Fact]
    public void Create_ValidData_ReturnsOrderItem()
    {
        var product = Product.Create("Notebook", 100m);

        var item = OrderItem.Create(product, 3);

        item.Quantity.Should().Be(3);
        item.UnitPrice.Should().Be(100m);
        item.ProductId.Should().Be(product.Id);
    }

    [Fact]
    public void Create_NullProduct_ThrowsDomainException()
    {
        var act = () => OrderItem.Create(null!, 2);

        act.Should().Throw<DomainException>().WithMessage("O item deve referenciar um produto.");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Create_ZeroOrNegativeQuantity_ThrowsDomainException(int quantity)
    {
        var product = Product.Create("Notebook", 100m);

        var act = () => OrderItem.Create(product, quantity);

        act.Should().Throw<DomainException>().WithMessage("A quantidade do item deve ser maior que zero.");
    }

    [Fact]
    public void Create_UnitPriceCopiedFromProduct()
    {
        var product = Product.Create("Mouse", 49.90m);

        var item = OrderItem.Create(product, 1);

        item.UnitPrice.Should().Be(49.90m);
    }
}
