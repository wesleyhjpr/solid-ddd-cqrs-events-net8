using Catalog.Domain.Products;
using MediatR;
using BuildingBlocks.Results;

namespace Catalog.Application.Products.Queries;

public interface IProductReadRepository
{
    Task<Product?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<IReadOnlyList<Product>> ListAsync(CancellationToken ct);
    Task<(IReadOnlyList<Product> items, int total)> SearchAsync(int page, int size, string? search, decimal? minPrice, decimal? maxPrice, CancellationToken ct);
}

public sealed class GetProductByIdHandler(IProductReadRepository repo) : IRequestHandler<GetProductByIdQuery, ProductDto?>
{
    public async Task<ProductDto?> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        var p = await repo.GetByIdAsync(request.Id, cancellationToken);
        return p is null ? null : new ProductDto(p.Id, p.Name, p.Price);
    }
}

public sealed class ListProductsHandler(IProductReadRepository repo) : IRequestHandler<ListProductsQuery, PagedResult<ProductDto>>
{
    public async Task<PagedResult<ProductDto>> Handle(ListProductsQuery request, CancellationToken cancellationToken)
    {
        var (items, total) = await repo.SearchAsync(request.Page, request.Size, request.Search, request.MinPrice, request.MaxPrice, cancellationToken);
        return new PagedResult<ProductDto>
        {
            Items = items.Select(p => new ProductDto(p.Id, p.Name, p.Price)).ToList(),
            Total = total,
            Page = request.Page,
            Size = request.Size
        };
    }
}
