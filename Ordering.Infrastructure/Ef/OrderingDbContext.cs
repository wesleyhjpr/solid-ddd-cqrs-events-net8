using Microsoft.EntityFrameworkCore;
using Ordering.Domain.Orders;
using BuildingBlocks.Domain;
using BuildingBlocks.Messaging;
using System.Text.Json;
using BuildingBlocks.Validation;

namespace Ordering.Infrastructure.Ef;

public sealed class OrderingDbContext(DbContextOptions<OrderingDbContext> options) : DbContext(options)
{
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Order>(b =>
        {
            b.HasKey(x => x.Id);
            b.Property(x => x.CustomerId);
            b.OwnsMany(x => x.Items, nb =>
            {
                nb.WithOwner().HasForeignKey("OrderId");
                nb.ToTable("OrderItem");
                nb.HasKey("OrderId", nameof(OrderItem.Id));
                nb.Property(p => p.Id).ValueGeneratedOnAdd();
                nb.Property(x => x.ProductId);
                nb.Property(x => x.Quantity);
                nb.Property(x => x.UnitPrice).HasColumnType("decimal(18,2)");
            });
            b.Ignore(x => x.DomainEvents);
            b.Ignore(x => x.Notifications);
        });

        modelBuilder.Entity<OutboxMessage>(b =>
        {
            b.ToTable("OutboxMessages_Ordering");
            b.HasKey(x => x.Id);
            b.Property(x => x.Type).IsRequired();
            b.Property(x => x.Content).IsRequired();
        });

        // Ignore validation notifications type globally
        modelBuilder.Ignore<Notification>();
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var domainEvents = ChangeTracker
            .Entries<AggregateRoot>()
            .SelectMany(e => e.Entity.DomainEvents)
            .ToList();

        foreach (var aggregate in ChangeTracker.Entries<AggregateRoot>())
        {
            aggregate.Entity.ClearDomainEvents();
        }

        foreach (var e in domainEvents)
        {
            var message = new OutboxMessage
            {
                OccurredOnUtc = DateTime.UtcNow,
                Type = e.GetType().FullName ?? e.GetType().Name,
                Content = JsonSerializer.Serialize(e, e.GetType())
            };
            OutboxMessages.Add(message);
        }

        return await base.SaveChangesAsync(cancellationToken);
    }
}
