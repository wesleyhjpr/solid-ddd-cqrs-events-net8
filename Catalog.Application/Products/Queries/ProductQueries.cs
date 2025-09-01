using MediatR;
using BuildingBlocks.Results;

namespace Catalog.Application.Products.Queries;

public sealed record ProductDto(Guid Id, string Name, decimal Price);

public sealed record GetProductByIdQuery(Guid Id) : IRequest<ProductDto?>;

public sealed record ListProductsQuery(int Page = 1, int Size = 20, string? Search = null, decimal? MinPrice = null, decimal? MaxPrice = null) : IRequest<PagedResult<ProductDto>>;
