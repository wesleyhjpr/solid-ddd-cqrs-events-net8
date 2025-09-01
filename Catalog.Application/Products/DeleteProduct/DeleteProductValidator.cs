using BuildingBlocks.Validation;

namespace Catalog.Application.Products.DeleteProduct;

public sealed class DeleteProductValidator : IValidator<DeleteProductCommand>
{
    public IEnumerable<Notification> Validate(DeleteProductCommand instance)
    {
        if (instance.Id == Guid.Empty)
            yield return new Notification(nameof(instance.Id), "Id is required");
    }
}
