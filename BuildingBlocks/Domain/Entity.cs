using BuildingBlocks.Validation;

namespace BuildingBlocks.Domain;

public abstract class Entity : Notifiable
{
    public Guid Id { get; protected set; } = Guid.NewGuid();
}
