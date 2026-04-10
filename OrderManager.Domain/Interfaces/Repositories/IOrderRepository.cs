using OrderManager.Domain.Entities;
using OrderManager.Domain.Filters;

namespace OrderManager.Domain.Interfaces.Repositories
{
    public interface IOrderRepository : IBaseRepository<Order>
    {
        Task<IEnumerable<Order>> GetAllAsync(OrderFilter filter, CancellationToken cancellationToken = default);
    }
}
