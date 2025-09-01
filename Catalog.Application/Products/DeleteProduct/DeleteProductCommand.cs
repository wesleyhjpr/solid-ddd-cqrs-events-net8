using MediatR;
using BuildingBlocks.Results;

namespace Catalog.Application.Products.DeleteProduct;

public sealed record DeleteProductCommand(Guid Id) : IRequest<Result>;
