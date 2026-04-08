using OrderManager.Domain.Exceptions;

namespace OrderManager.Domain.Entities
{
    public class Product : BaseEntity
    {
        public string Name { get; private set; }
        public decimal Price { get; private set; }

        private Product() { }

        public static Product Create(string name, decimal price)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new DomainException("O produto deve ter um nome.");
            if (price <= 0)
                throw new DomainException("O valor do produto deve ser maior que zero.");

            return new Product
            {
                Name = name,
                Price = price,
                CreatedAt = DateTime.UtcNow
            };

        }
    }
}
