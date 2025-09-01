using MediatR;
using Ordering.Domain.Orders;
using BuildingBlocks.Results;
using BuildingBlocks.Validation;

namespace Ordering.Application.Orders.CreateOrder;

public sealed class CreateOrderHandler : IRequestHandler<CreateOrderCommand, Result<Guid>>
{
    private readonly IOrderRepository _repo;
    private readonly IPublisher _publisher;
    private readonly IValidator<CreateOrderCommand> _validator;

    public CreateOrderHandler(IOrderRepository repo, IPublisher publisher, IValidator<CreateOrderCommand> validator)
    {
        _repo = repo;
        _publisher = publisher;
        _validator = validator;
    }

    public async Task<Result<Guid>> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        var notifications = _validator.Validate(request).ToArray();
        if (notifications.Length > 0)
            return Result<Guid>.Failure(notifications);

        var order = new Order(request.CustomerId);
        foreach (var item in request.Items)
        {
            order.AddItem(item.ProductId, item.Quantity, item.UnitPrice);
        }

        if (!order.IsValid)
            return Result<Guid>.Failure(order.Notifications);

        await _repo.AddAsync(order, cancellationToken);
        foreach (var e in order.DomainEvents)
        {
            await _publisher.Publish(e, cancellationToken);
        }
        order.ClearDomainEvents();

        return Result<Guid>.Success(order.Id);
    }
}

public interface IOrderRepository
{
    Task AddAsync(Order order, CancellationToken ct);
}
