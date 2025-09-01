using MediatR;
using BuildingBlocks.Results;

namespace Ordering.Application.Orders.CreateOrder;

public sealed record CreateOrderCommand(Guid CustomerId, IEnumerable<OrderItemDto> Items) : IRequest<Result<Guid>>;

public sealed record OrderItemDto(Guid ProductId, int Quantity, decimal UnitPrice);
