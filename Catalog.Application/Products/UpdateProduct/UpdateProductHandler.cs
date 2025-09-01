using Catalog.Application.Products;
using MediatR;
using Catalog.Domain.Products;
using BuildingBlocks.Validation;
using BuildingBlocks.Results;

namespace Catalog.Application.Products.UpdateProduct;

public sealed class UpdateProductHandler(IProductRepository repo, IValidator<UpdateProductCommand> validator) : IRequestHandler<UpdateProductCommand, Result>
{
    public async Task<Result> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var notifications = validator.Validate(request).ToArray();
        if (notifications.Length > 0)
        {
            return Result.Failure(notifications);
        }

        var product = await repo.LoadAsync(request.Id, cancellationToken);
        if (product is null)
            return Result.Failure(new Notification("Id", "Product not found"));

        product.Rename(request.Name);
        product.ChangePrice(request.Price);
        if (!product.IsValid)
        {
            return Result.Failure(product.Notifications);
        }

        await repo.UpdateAsync(product, cancellationToken);
        return Result.Success();
    }
}
