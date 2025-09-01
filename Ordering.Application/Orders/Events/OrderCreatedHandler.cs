using MediatR;
using Microsoft.Extensions.Logging;
using Ordering.Domain.Orders;

namespace Ordering.Application.Orders.Events;

public sealed class OrderCreatedHandler(ILogger<OrderCreatedHandler> logger) : INotificationHandler<OrderCreatedDomainEvent>
{
    public Task Handle(OrderCreatedDomainEvent notification, CancellationToken cancellationToken)
    {
        logger.LogInformation("Order created: {OrderId} for Customer {CustomerId}", notification.OrderId, notification.CustomerId);
        return Task.CompletedTask;
    }
}
