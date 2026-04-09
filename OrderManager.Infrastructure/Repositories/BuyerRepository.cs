using Microsoft.EntityFrameworkCore;
using OrderManager.Domain.Entities;
using OrderManager.Domain.Interfaces.Repositories;
using OrderManager.Infrastructure.Data;

namespace OrderManager.Infrastructure.Repositories
{
    public class BuyerRepository : IBuyerRepository
    {
        private readonly AppDbContext _context;

        public BuyerRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Buyer entity, CancellationToken cancellationToken = default)
        {
            _context.Buyers.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<IEnumerable<Buyer>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Buyers.AsNoTracking().ToListAsync(cancellationToken);
        }

        public async Task<Buyer?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
        {
            return await _context.Buyers.FindAsync(id, cancellationToken);
        }

        public async Task UpdateAsync(Buyer entity, CancellationToken cancellationToken = default)
        {
            _context.Buyers.Update(entity);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
