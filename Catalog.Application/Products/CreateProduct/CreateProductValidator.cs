using BuildingBlocks.Validation;

namespace Catalog.Application.Products.CreateProduct;

public sealed class CreateProductValidator : IValidator<CreateProductCommand>
{
    public IEnumerable<Notification> Validate(CreateProductCommand instance)
    {
        if (string.IsNullOrWhiteSpace(instance.Name))
            yield return new Notification(nameof(instance.Name), "Name is required");
        if (instance.Price <= 0)
            yield return new Notification(nameof(instance.Price), "Price must be greater than zero");
    }
}
