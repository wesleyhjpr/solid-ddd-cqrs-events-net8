using BuildingBlocks.Validation;

namespace Ordering.Application.Orders.CreateOrder;

public sealed class CreateOrderValidator : IValidator<CreateOrderCommand>
{
    public IEnumerable<Notification> Validate(CreateOrderCommand instance)
    {
        if (instance.CustomerId == Guid.Empty)
            yield return new Notification(nameof(instance.CustomerId), "CustomerId is required");
        if (instance.Items is null || !instance.Items.Any())
            yield return new Notification(nameof(instance.Items), "At least one item is required");
        else
        {
            var index = 0;
            foreach (var i in instance.Items)
            {
                if (i.ProductId == Guid.Empty)
                    yield return new Notification($"Items[{index}].ProductId", "ProductId is required");
                if (i.Quantity <= 0)
                    yield return new Notification($"Items[{index}].Quantity", "Quantity must be greater than zero");
                if (i.UnitPrice <= 0)
                    yield return new Notification($"Items[{index}].UnitPrice", "UnitPrice must be greater than zero");
                index++;
            }
        }
    }
}
