using Microsoft.EntityFrameworkCore;
using Ordering.Application.Orders.CreateOrder;
using Ordering.Domain.Orders;
using Ordering.Infrastructure.Ef;

namespace Ordering.Infrastructure.Orders;

public sealed class EfOrderRepository(OrderingDbContext db) : IOrderRepository
{
    public async Task AddAsync(Order order, CancellationToken ct)
    {
        await db.Orders.AddAsync(order, ct);
        await db.SaveChangesAsync(ct);
    }
}
