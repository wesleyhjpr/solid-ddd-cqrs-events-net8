using Microsoft.EntityFrameworkCore;
using Ordering.Application.Orders.Queries;
using Ordering.Domain.Orders;
using Ordering.Infrastructure.Ef;

namespace Ordering.Infrastructure.Orders;

public sealed class EfOrderReadRepository(OrderingDbContext db) : IOrderReadRepository
{
    public Task<Order?> GetByIdAsync(Guid id, CancellationToken ct)
        => db.Orders.AsNoTracking().Include(o => o.Items).FirstOrDefaultAsync(o => o.Id == id, ct)!;

    public async Task<IReadOnlyList<Order>> ListAsync(CancellationToken ct)
        => await db.Orders.AsNoTracking().Include(o => o.Items).ToListAsync(ct);
}
