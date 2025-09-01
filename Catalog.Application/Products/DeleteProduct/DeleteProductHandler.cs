using Catalog.Application.Products;
using MediatR;
using BuildingBlocks.Validation;
using BuildingBlocks.Results;

namespace Catalog.Application.Products.DeleteProduct;

public sealed class DeleteProductHandler(IProductRepository repo, IValidator<DeleteProductCommand> validator) : IRequestHandler<DeleteProductCommand, Result>
{
    public async Task<Result> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        var notifications = validator.Validate(request).ToArray();
        if (notifications.Length > 0)
            return Result.Failure(notifications);

        await repo.DeleteAsync(request.Id, cancellationToken);
        return Result.Success();
    }
}
