using OrderManager.Domain.Entities;
using OrderManager.Domain.Enums;
using OrderManager.Domain.Exceptions;

namespace OrderManager.Tests.Domain;

public class OrderTests
{
    private static Buyer CreateBuyer() => Buyer.Create("João", "joao@email.com");
    private static List<OrderItem> CreateItems() =>
        [OrderItem.Create(Product.Create("Notebook", 100m), 2)];


    [Fact]
    public void Create_ValidData_ReturnsOrderWithStatusIniciado()
    {
        var order = Order.Create(CreateBuyer(), CreateItems());

        order.Status.Should().Be(OrderStatus.Iniciado);
        order.Items.Should().HaveCount(1);
    }

    [Fact]
    public void Create_NullBuyer_ThrowsDomainException()
    {
        var act = () => Order.Create(null!, CreateItems());

        act.Should().Throw<DomainException>().WithMessage("Um pedido deve possuir um comprador.");
    }

    [Fact]
    public void Create_EmptyItems_ThrowsDomainException()
    {
        var act = () => Order.Create(CreateBuyer(), []);

        act.Should().Throw<DomainException>().WithMessage("Um pedido deve possuir pelo menos um item.");
    }

    [Fact]
    public void Create_NullItems_ThrowsDomainException()
    {
        var act = () => Order.Create(CreateBuyer(), null!);

        act.Should().Throw<DomainException>().WithMessage("Um pedido deve possuir pelo menos um item.");
    }

    [Fact]
    public void Create_Total_CalculatedCorrectly()
    {
        var items = new List<OrderItem>
        {
            OrderItem.Create(Product.Create("Notebook", 100m), 2),
            OrderItem.Create(Product.Create("Mouse", 50m), 3)
        };
        var order = Order.Create(CreateBuyer(), items);

        order.Total.Should().Be(350m);
    }

    [Fact]
    public void Process_StatusIniciado_ChangesToProcessado()
    {
        var order = Order.Create(CreateBuyer(), CreateItems());

        order.Process();

        order.Status.Should().Be(OrderStatus.Processado);
    }

    [Fact]
    public void Process_StatusNaoIniciado_ThrowsDomainException()
    {
        var order = Order.Create(CreateBuyer(), CreateItems());
        order.Process();

        var act = () => order.Process();

        act.Should().Throw<DomainException>().WithMessage("Apenas pedidos iniciados podem ser processados.");
    }

    [Fact]
    public void Ship_StatusProcessado_ChangesToEnviado()
    {
        var order = Order.Create(CreateBuyer(), CreateItems());
        order.Process();

        order.Ship();

        order.Status.Should().Be(OrderStatus.Enviado);
    }

    [Fact]
    public void Ship_StatusIniciado_ThrowsDomainException()
    {
        var order = Order.Create(CreateBuyer(), CreateItems());

        var act = () => order.Ship();

        act.Should().Throw<DomainException>().WithMessage("Apenas pedidos processados podem ser enviados.");
    }

    [Fact]
    public void Cancel_StatusIniciado_ChangesToCancelado()
    {
        var order = Order.Create(CreateBuyer(), CreateItems());

        order.Cancel();

        order.Status.Should().Be(OrderStatus.Cancelado);
    }

    [Fact]
    public void Cancel_StatusProcessado_ChangesToCancelado()
    {
        var order = Order.Create(CreateBuyer(), CreateItems());
        order.Process();

        order.Cancel();

        order.Status.Should().Be(OrderStatus.Cancelado);
    }

    [Fact]
    public void Cancel_StatusEnviado_ThrowsDomainException()
    {
        var order = Order.Create(CreateBuyer(), CreateItems());
        order.Process();
        order.Ship();

        var act = () => order.Cancel();

        act.Should().Throw<DomainException>().WithMessage("Apenas pedidos iniciados ou processados podem ser cancelados.");
    }

    [Fact]
    public void UpdateItems_StatusIniciado_UpdatesItems()
    {
        var order = Order.Create(CreateBuyer(), CreateItems());
        var newItems = new List<OrderItem>
        {
            OrderItem.Create(Product.Create("Teclado", 80m), 1)
        };

        order.UpdateItems(newItems);

        order.Items.Should().HaveCount(1);
    }

    [Fact]
    public void UpdateItems_StatusProcessado_ThrowsDomainException()
    {
        var order = Order.Create(CreateBuyer(), CreateItems());
        order.Process();

        var act = () => order.UpdateItems(CreateItems());

        act.Should().Throw<DomainException>().WithMessage("O pedido atual não pode ser atualizado.");
    }

    [Fact]
    public void UpdateItems_EmptyList_ThrowsDomainException()
    {
        var order = Order.Create(CreateBuyer(), CreateItems());

        var act = () => order.UpdateItems([]);

        act.Should().Throw<DomainException>().WithMessage("Um pedido deve possuir pelo menos um item.");
    }
}
