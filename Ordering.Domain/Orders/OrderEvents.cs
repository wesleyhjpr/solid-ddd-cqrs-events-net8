using BuildingBlocks.Domain;

namespace Ordering.Domain.Orders;

public sealed record OrderCreatedDomainEvent(Guid OrderId, Guid CustomerId) : IDomainEvent
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}

public sealed record OrderItemAddedDomainEvent(Guid OrderId, Guid ProductId, int Quantity, decimal UnitPrice) : IDomainEvent
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
