using Microsoft.EntityFrameworkCore;
using OrderManager.Domain.Entities;
using OrderManager.Domain.Enums;
using OrderManager.Domain.Filters;
using OrderManager.Domain.Interfaces.Repositories;
using OrderManager.Infrastructure.Data;

namespace OrderManager.Infrastructure.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly AppDbContext _context;

        public OrderRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Order entity, CancellationToken cancellationToken = default)
        {
            _context.Orders.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<IEnumerable<Order>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Orders.AsNoTracking().ToListAsync(cancellationToken);
        }

        public async Task<Order?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
        {
            return await _context.Orders
                .Include(o => o.Buyer)
                .Include(o => o.Items)
                    .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(o => o.Id == id, cancellationToken);
        }

        public async Task UpdateAsync(Order entity, CancellationToken cancellationToken = default)
        {
            _context.Orders.Update(entity);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<IEnumerable<Order>> GetAllAsync(OrderFilter filter, CancellationToken cancellationToken = default)
        {
            var query = _context.Orders
                .Include(o => o.Buyer)
                .Include(o => o.Items)
                    .ThenInclude(i => i.Product)
                .AsNoTracking()
                .AsQueryable();

            if (filter.BuyerId.HasValue)
                query = query.Where(o => o.BuyerId == filter.BuyerId.Value);

            if (!string.IsNullOrWhiteSpace(filter.Status) && Enum.TryParse<OrderStatus>(filter.Status, out var status))
                query = query.Where(o => o.Status == status);

            return await query.ToListAsync(cancellationToken);
        }
    }
}
