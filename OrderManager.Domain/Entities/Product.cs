using OrderManager.Domain.Exceptions;

namespace OrderManager.Domain.Entities
{
    public class Product : BaseEntity
    {
        public string Name { get; private set; } = null!;
        public decimal Price { get; private set; }

        private Product() { }

        public static Product Create(string name, decimal price)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new DomainException("O produto deve ter um nome.");
            if (price <= 0)
                throw new DomainException("O preço do produto deve ser maior que zero.");

            return new Product
            {
                Name = name,
                Price = price,
                CreatedAt = DateTime.UtcNow
            };

        }

        public void UpdatePrice(decimal newPrice)
        {
            if (newPrice <= 0)
                throw new DomainException("O preço do produto deve ser maior que zero.");

            Price = newPrice;
            UpdatedAt = DateTime.UtcNow;
        }

        public void UpdateName(string newName)
        {
            if (string.IsNullOrWhiteSpace(newName))
                throw new DomainException("O produto deve ter um nome.");

            Name = newName;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
