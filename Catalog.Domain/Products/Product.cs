using BuildingBlocks.Domain;

namespace Catalog.Domain.Products;

public sealed class Product : AggregateRoot
{
    public string Name { get; private set; } = string.Empty;
    public decimal Price { get; private set; }

    private Product() { }

    public Product(string name, decimal price)
    {
        Rename(name);
        ChangePrice(price);
        if (IsValid)
        {
            AddDomainEvent(new ProductCreatedDomainEvent(Id, Name, Price));
        }
    }

    public void ChangePrice(decimal newPrice)
    {
        if (newPrice <= 0) AddNotification(nameof(Price), "Price must be greater than zero");
        else Price = newPrice;
        if (IsValid)
            AddDomainEvent(new ProductPriceChangedDomainEvent(Id, Price));
    }

    public void Rename(string newName)
    {
        if (string.IsNullOrWhiteSpace(newName)) AddNotification(nameof(Name), "Name is required");
        else Name = newName.Trim();
        // Could raise ProductRenamedDomainEvent if needed
    }
}
