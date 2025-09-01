namespace BuildingBlocks.Validation;

public interface IValidator<T>
{
    IEnumerable<Notification> Validate(T instance);
}
