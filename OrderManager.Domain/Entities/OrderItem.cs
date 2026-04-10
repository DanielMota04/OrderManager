using OrderManager.Domain.Exceptions;

namespace OrderManager.Domain.Entities
{
    public class OrderItem : BaseEntity
    {
        public int Quantity { get; private set; }
        public decimal UnitPrice { get; private set; }
        public long OrderId { get; private set; }
        public long ProductId { get; private set; }
        public Product Product { get; private set; } = null!;

        private OrderItem() { }

        public static OrderItem Create(Product product, int quantity) 
        {
            if (product is null)
                throw new DomainException("O item deve referenciar um produto.");

            if (quantity <= 0)
                throw new DomainException("A quantidade do item deve ser maior que zero.");

            return new OrderItem
            {
                Quantity = quantity,
                UnitPrice = product.Price,
                ProductId = product.Id,
                Product = product,
                CreatedAt = DateTime.UtcNow,
            };
        }
    }
}
