using BuildingBlocks.Validation;

namespace Catalog.Application.Products.UpdateProduct;

public sealed class UpdateProductValidator : IValidator<UpdateProductCommand>
{
    public IEnumerable<Notification> Validate(UpdateProductCommand instance)
    {
        if (instance.Id == Guid.Empty)
            yield return new Notification(nameof(instance.Id), "Id is required");
        if (string.IsNullOrWhiteSpace(instance.Name))
            yield return new Notification(nameof(instance.Name), "Name is required");
        if (instance.Price <= 0)
            yield return new Notification(nameof(instance.Price), "Price must be greater than zero");
    }
}
