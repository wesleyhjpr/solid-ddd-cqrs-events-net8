using BuildingBlocks.Domain;

namespace Catalog.Domain.Products;

public sealed record ProductCreatedDomainEvent(Guid ProductId, string Name, decimal Price) : IDomainEvent
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
