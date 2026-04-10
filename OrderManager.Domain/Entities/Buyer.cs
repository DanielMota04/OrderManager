using OrderManager.Domain.Exceptions;

namespace OrderManager.Domain.Entities
{
    public class Buyer : BaseEntity
    {
        public string Name { get; private set; } = null!;
        public string Email { get; private set; } = null!;

        private Buyer() { }

        public static Buyer Create(string name, string email)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new DomainException("O comprador deve ter um nome.");

            if (string.IsNullOrWhiteSpace(email))
                throw new DomainException("O comprador deve ter um e-mail.");

            return new Buyer
            {
                Name = name,
                Email = email,
                CreatedAt = DateTime.UtcNow
            };
        }
    }
}
