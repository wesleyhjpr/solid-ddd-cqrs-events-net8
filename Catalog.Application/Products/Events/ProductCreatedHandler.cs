using Catalog.Domain.Products;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Catalog.Application.Products.Events;

public sealed class ProductCreatedHandler(ILogger<ProductCreatedHandler> logger) : INotificationHandler<ProductCreatedDomainEvent>
{
    public Task Handle(ProductCreatedDomainEvent notification, CancellationToken cancellationToken)
    {
        logger.LogInformation("Product created: {ProductId} - {Name} - {Price}", notification.ProductId, notification.Name, notification.Price);
        return Task.CompletedTask;
    }
}
