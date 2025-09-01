using BuildingBlocks.Domain;

namespace Catalog.Domain.Products;

public sealed record ProductPriceChangedDomainEvent(Guid ProductId, decimal NewPrice) : IDomainEvent
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
