using Catalog.Domain.Products;
using MediatR;
using Catalog.Application.Products;
using BuildingBlocks.Validation;
using BuildingBlocks.Results;

namespace Catalog.Application.Products.CreateProduct;

public sealed class CreateProductHandler : IRequestHandler<CreateProductCommand, Result<Guid>>
{
    private readonly IProductRepository _repo;
    private readonly IPublisher _publisher;
    private readonly IValidator<CreateProductCommand> _validator;

    public CreateProductHandler(IProductRepository repo, IPublisher publisher, IValidator<CreateProductCommand> validator)
    {
        _repo = repo;
        _publisher = publisher;
        _validator = validator;
    }

    public async Task<Result<Guid>> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var notifications = _validator.Validate(request).ToArray();
        if (notifications.Length > 0)
        {
            return Result<Guid>.Failure(notifications);
        }

        var product = new Product(request.Name, request.Price);
        await _repo.AddAsync(product, cancellationToken);

        // Publish domain events as notifications (simple integration events example)
        foreach (var e in product.DomainEvents)
        {
            await _publisher.Publish(e, cancellationToken);
        }
        product.ClearDomainEvents();

        return Result<Guid>.Success(product.Id);
    }
}
