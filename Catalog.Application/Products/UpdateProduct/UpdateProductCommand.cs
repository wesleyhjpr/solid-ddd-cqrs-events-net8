using MediatR;
using BuildingBlocks.Results;

namespace Catalog.Application.Products.UpdateProduct;

public sealed record UpdateProductCommand(Guid Id, string Name, decimal Price) : IRequest<Result>;
