using MediatR;
using BuildingBlocks.Results;

namespace Catalog.Application.Products.CreateProduct;

public sealed record CreateProductCommand(string Name, decimal Price) : IRequest<Result<Guid>>;
