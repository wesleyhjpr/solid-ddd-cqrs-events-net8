using MediatR;

namespace Ordering.Application.Orders.Queries;

public sealed record OrderItemDto(Guid ProductId, int Quantity, decimal UnitPrice);
public sealed record OrderDto(Guid Id, Guid CustomerId, IEnumerable<OrderItemDto> Items);

public sealed record GetOrderByIdQuery(Guid Id) : IRequest<OrderDto?>;
public sealed record ListOrdersQuery() : IRequest<IEnumerable<OrderDto>>;
