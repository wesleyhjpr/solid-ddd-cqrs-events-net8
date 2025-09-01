using BuildingBlocks.Messaging;
using Catalog.Infrastructure.Ef;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Ordering.Infrastructure.Ef;

namespace Api.Background;

public sealed class OutboxProcessor(IServiceScopeFactory scopeFactory, ILogger<OutboxProcessor> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = scopeFactory.CreateScope();
                var catalogDb = scope.ServiceProvider.GetRequiredService<CatalogDbContext>();
                var orderingDb = scope.ServiceProvider.GetRequiredService<OrderingDbContext>();

                await ProcessOutbox(catalogDb, stoppingToken);
                await ProcessOutbox(orderingDb, stoppingToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Outbox processing failed");
            }

            await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
        }
    }

    private static async Task ProcessOutbox(DbContext db, CancellationToken ct)
    {
        var set = db.Set<OutboxMessage>();
        var messages = await set.Where(m => m.ProcessedOnUtc == null).OrderBy(m => m.OccurredOnUtc).Take(50).ToListAsync(ct);
        foreach (var m in messages)
        {
            try
            {
                // Simulate publishing to a message broker
                Console.WriteLine($"[OUTBOX] {m.Type} @ {m.OccurredOnUtc:o}: {m.Content}");
                m.ProcessedOnUtc = DateTime.UtcNow;
            }
            catch (Exception ex)
            {
                m.Error = ex.Message;
            }
        }
        if (messages.Count > 0)
        {
            await db.SaveChangesAsync(ct);
        }
    }
}
