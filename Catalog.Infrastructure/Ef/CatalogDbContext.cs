using Catalog.Domain.Products;
using Microsoft.EntityFrameworkCore;
using BuildingBlocks.Domain;
using BuildingBlocks.Messaging;
using System.Text.Json;
using BuildingBlocks.Validation;

namespace Catalog.Infrastructure.Ef;

public sealed class CatalogDbContext(DbContextOptions<CatalogDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>(b =>
        {
            b.HasKey(x => x.Id);
            b.Property(x => x.Name).IsRequired();
            b.Property(x => x.Price).HasColumnType("decimal(18,2)");
            b.Ignore(x => x.DomainEvents);
            b.Ignore(x => x.Notifications);
        });

        modelBuilder.Entity<OutboxMessage>(b =>
        {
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
