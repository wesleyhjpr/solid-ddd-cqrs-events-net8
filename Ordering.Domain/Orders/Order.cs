using BuildingBlocks.Domain;

namespace Ordering.Domain.Orders;

public sealed class Order : AggregateRoot
{
    private readonly List<OrderItem> _items = new();

    public Guid CustomerId { get; private set; }
    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

    private Order() { }

    public Order(Guid customerId)
    {
        if (customerId == Guid.Empty) AddNotification(nameof(CustomerId), "CustomerId is required");
        else CustomerId = customerId;
        if (IsValid)
        {
            AddDomainEvent(new OrderCreatedDomainEvent(Id, CustomerId));
        }
    }

    public void AddItem(Guid productId, int quantity, decimal unitPrice)
    {
        if (productId == Guid.Empty) AddNotification(nameof(productId), "ProductId is required");
        if (quantity <= 0) AddNotification(nameof(quantity), "Quantity must be greater than zero");
        if (unitPrice <= 0) AddNotification(nameof(unitPrice), "UnitPrice must be greater than zero");
        if (IsValid)
        {
            _items.Add(new OrderItem(productId, quantity, unitPrice));
            AddDomainEvent(new OrderItemAddedDomainEvent(Id, productId, quantity, unitPrice));
        }
    }
}

public sealed class OrderItem
{
    public int Id { get; private set; }
    public Guid ProductId { get; private set; }
    public int Quantity { get; private set; }
    public decimal UnitPrice { get; private set; }

    private OrderItem() { }

    public OrderItem(Guid productId, int quantity, decimal unitPrice)
    {
        ProductId = productId;
        Quantity = quantity;
        UnitPrice = unitPrice;
    }
}
