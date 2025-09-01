using MediatR;
using Ordering.Domain.Orders;

namespace Ordering.Application.Orders.Queries;

public interface IOrderReadRepository
{
    Task<Order?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<IReadOnlyList<Order>> ListAsync(CancellationToken ct);
}

public sealed class GetOrderByIdHandler(IOrderReadRepository repo) : IRequestHandler<GetOrderByIdQuery, OrderDto?>
{
    public async Task<OrderDto?> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
    {
        var o = await repo.GetByIdAsync(request.Id, cancellationToken);
        return o is null ? null : new OrderDto(o.Id, o.CustomerId, o.Items.Select(i => new OrderItemDto(i.ProductId, i.Quantity, i.UnitPrice)));
    }
}

public sealed class ListOrdersHandler(IOrderReadRepository repo) : IRequestHandler<ListOrdersQuery, IEnumerable<OrderDto>>
{
    public async Task<IEnumerable<OrderDto>> Handle(ListOrdersQuery request, CancellationToken cancellationToken)
    {
        var list = await repo.ListAsync(cancellationToken);
        return list.Select(o => new OrderDto(o.Id, o.CustomerId, o.Items.Select(i => new OrderItemDto(i.ProductId, i.Quantity, i.UnitPrice))));
    }
}
