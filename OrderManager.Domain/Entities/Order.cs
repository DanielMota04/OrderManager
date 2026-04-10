using OrderManager.Domain.Enums;
using OrderManager.Domain.Exceptions;

namespace OrderManager.Domain.Entities
{
    public class Order : BaseEntity
    {
        public long BuyerId { get; private set; }
        public Buyer Buyer { get; private set; } = null!;
        public OrderStatus Status { get; private set; }
        public ICollection<OrderItem> Items { get; private set; } = new List<OrderItem>();

        private Order() { }

        public static Order Create(Buyer buyer, ICollection<OrderItem> items)
        {
            if (buyer is null)
                throw new DomainException("Um pedido deve possuir um comprador.");

            if (items is null || items.Count <= 0)
                throw new DomainException("Um pedido deve possuir pelo menos um item.");

            return new Order
            {
                BuyerId = buyer.Id,
                Buyer = buyer,
                Status = OrderStatus.Iniciado,
                Items = items,
                CreatedAt = DateTime.UtcNow
            };
        }

        public void UpdateItems(ICollection<OrderItem> items)
        {
            if (!Status.Equals(OrderStatus.Iniciado))
                throw new DomainException("O pedido atual não pode ser atualizado.");

            if (items is null || items.Count <= 0)
                throw new DomainException("Um pedido deve possuir pelo menos um item.");

            Items = items;
            UpdatedAt = DateTime.UtcNow;
        }

        public void Cancel()
        {
            if (!Status.Equals(OrderStatus.Iniciado) && !Status.Equals(OrderStatus.Processado))
                throw new DomainException("Apenas pedidos iniciados ou processados podem ser cancelados.");
            Status = OrderStatus.Cancelado;
            UpdatedAt = DateTime.UtcNow;
        }

        public void Process()
        {
            if (!Status.Equals(OrderStatus.Iniciado))
                throw new DomainException("Apenas pedidos iniciados podem ser processados.");
            Status = OrderStatus.Processado;
            UpdatedAt = DateTime.UtcNow;
        }

        public void Ship()
        {
            if (!Status.Equals(OrderStatus.Processado))
                throw new DomainException("Apenas pedidos processados podem ser enviados.");
            Status = OrderStatus.Enviado;
            UpdatedAt = DateTime.UtcNow;
        }
        public decimal Total => Items.Sum(i => i.UnitPrice * i.Quantity);
    }
}
