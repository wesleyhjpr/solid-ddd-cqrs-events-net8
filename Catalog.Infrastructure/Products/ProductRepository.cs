using Catalog.Application.Products;
using Catalog.Application.Products.Queries;
using Catalog.Domain.Products;
using Catalog.Infrastructure.Ef;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Infrastructure.Products;

public sealed class EfProductRepository(CatalogDbContext db) : IProductRepository, IProductReadRepository
{
    public async Task AddAsync(Product product, CancellationToken ct)
    {
        await db.Products.AddAsync(product, ct);
        await db.SaveChangesAsync(ct);
    }

    public Task<Product?> LoadAsync(Guid id, CancellationToken ct)
        => db.Products.FirstOrDefaultAsync(p => p.Id == id, ct)!;

    public async Task UpdateAsync(Product product, CancellationToken ct)
    {
        db.Products.Update(product);
        await db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct)
    {
        var entity = await db.Products.FirstOrDefaultAsync(p => p.Id == id, ct);
        if (entity is null) return;
        db.Products.Remove(entity);
        await db.SaveChangesAsync(ct);
    }

    public Task<Product?> GetByIdAsync(Guid id, CancellationToken ct)
        => db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id, ct)!;

    public async Task<IReadOnlyList<Product>> ListAsync(CancellationToken ct)
        => await db.Products.AsNoTracking().ToListAsync(ct);

    public async Task<(IReadOnlyList<Product> items, int total)> SearchAsync(int page, int size, string? search, decimal? minPrice, decimal? maxPrice, CancellationToken ct)
    {
        var query = db.Products.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(p => p.Name.Contains(term));
        }
        if (minPrice.HasValue)
            query = query.Where(p => p.Price >= minPrice.Value);
        if (maxPrice.HasValue)
            query = query.Where(p => p.Price <= maxPrice.Value);

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderBy(p => p.Name)
            .Skip((Math.Max(1, page) - 1) * Math.Max(1, size))
            .Take(Math.Max(1, size))
            .ToListAsync(ct);
        return (items, total);
    }
}
