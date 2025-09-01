using Catalog.Application.Products;
using Catalog.Application.Products.CreateProduct;
using Catalog.Application.Products.Queries;
using Catalog.Application.Products.UpdateProduct;
using Catalog.Application.Products.DeleteProduct;
using Catalog.Infrastructure.Ef;
using Catalog.Infrastructure.Products;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Ordering.Application.Orders.CreateOrder;
using Ordering.Application.Orders.Queries;
using Ordering.Infrastructure.Ef;
using Ordering.Infrastructure.Orders;
using BuildingBlocks.Validation;
using BuildingBlocks.Results;
using Api.Background;

var builder = WebApplication.CreateBuilder(args);

// Services
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// MediatR from all application assemblies
builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssemblies(
        typeof(CreateProductCommand).Assembly,
        typeof(CreateOrderCommand).Assembly
    );
});

// EF Core DbContexts (SQLite)
var dbPath = Path.Combine(AppContext.BaseDirectory, "app.db");
builder.Services.AddDbContext<CatalogDbContext>(opt => opt.UseSqlite($"Data Source={dbPath}", b => b.MigrationsHistoryTable("__EFMigrationsHistory_Catalog")));
builder.Services.AddDbContext<OrderingDbContext>(opt => opt.UseSqlite($"Data Source={dbPath}", b => b.MigrationsHistoryTable("__EFMigrationsHistory_Ordering")));

// Infra repositories
builder.Services.AddScoped<IProductRepository, EfProductRepository>();
builder.Services.AddScoped<IProductReadRepository, EfProductRepository>();
builder.Services.AddScoped<IOrderRepository, EfOrderRepository>();
builder.Services.AddScoped<IOrderReadRepository, EfOrderReadRepository>();

// Validators
builder.Services.AddScoped<IValidator<CreateProductCommand>, CreateProductValidator>();
builder.Services.AddScoped<IValidator<UpdateProductCommand>, UpdateProductValidator>();
builder.Services.AddScoped<IValidator<DeleteProductCommand>, DeleteProductValidator>();
builder.Services.AddScoped<IValidator<CreateOrderCommand>, CreateOrderValidator>();

// Hosted service for Outbox processing
builder.Services.AddHostedService<OutboxProcessor>();

var app = builder.Build();

// Global minimal exception handling for validation
app.Use(async (ctx, next) =>
{
    try { await next(); }
    catch (ArgumentException ex)
    {
        var problem = Results.ValidationProblem(new Dictionary<string, string[]> {
            { "Validation", new[]{ ex.Message } }
        });
        await problem.ExecuteAsync(ctx);
    }
});

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Ensure database via migrations
using (var scope = app.Services.CreateScope())
{
    var catalogDb = scope.ServiceProvider.GetRequiredService<CatalogDbContext>();
    var orderingDb = scope.ServiceProvider.GetRequiredService<OrderingDbContext>();
    await catalogDb.Database.MigrateAsync();
    await orderingDb.Database.MigrateAsync();

    // SEED: only when empty
    var sender = scope.ServiceProvider.GetRequiredService<ISender>();

    if (!await catalogDb.Products.AsNoTracking().AnyAsync())
    {
        var seedProducts = new[]
        {
            new CreateProductCommand("Notebook Gamer", 7500m),
            new CreateProductCommand("Mouse", 120m),
            new CreateProductCommand("Teclado Mecânico", 350m),
            new CreateProductCommand("Monitor 27\"", 1499.90m)
        };

        var productIds = new List<Guid>();
        foreach (var cmd in seedProducts)
        {
            var r = await sender.Send(cmd);
            if (r.IsSuccess) productIds.Add(r.Value);
        }

        if (!await orderingDb.Orders.AsNoTracking().AnyAsync() && productIds.Count >= 2)
        {
            var order1 = new CreateOrderCommand(
                Guid.NewGuid(),
                new[]
                {
                    new Ordering.Application.Orders.CreateOrder.OrderItemDto(productIds[0], 1, 7500m),
                    new Ordering.Application.Orders.CreateOrder.OrderItemDto(productIds[1], 1, 120m)
                }
            );

            var order2 = new CreateOrderCommand(
                Guid.NewGuid(),
                new[]
                {
                    new Ordering.Application.Orders.CreateOrder.OrderItemDto(productIds[2], 2, 350m)
                }
            );

            await sender.Send(order1);
            await sender.Send(order2);
        }
    }
}

// Catalog endpoints
app.MapPost("/catalog/products", async (CreateProductCommand cmd, ISender sender) =>
{
    var result = await sender.Send(cmd);
    return result.IsSuccess
        ? Results.Created($"/catalog/products/{result.Value}", new { id = result.Value })
        : Results.ValidationProblem(result.Errors.GroupBy(e => e.Key).ToDictionary(g => g.Key, g => g.Select(e => e.Message).ToArray()));
})
.WithName("CreateProduct")
.WithOpenApi();

app.MapPut("/catalog/products/{id:guid}", async (Guid id, UpdateProductCommand body, ISender sender) =>
{
    if (id != body.Id) return Results.BadRequest("Route id and body id must match");
    var result = await sender.Send(body);
    return result.IsSuccess
        ? Results.NoContent()
        : Results.ValidationProblem(result.Errors.GroupBy(e => e.Key).ToDictionary(g => g.Key, g => g.Select(e => e.Message).ToArray()));
})
.WithName("UpdateProduct")
.WithOpenApi();

app.MapDelete("/catalog/products/{id:guid}", async (Guid id, ISender sender) =>
{
    var result = await sender.Send(new DeleteProductCommand(id));
    return result.IsSuccess
        ? Results.NoContent()
        : Results.ValidationProblem(result.Errors.GroupBy(e => e.Key).ToDictionary(g => g.Key, g => g.Select(e => e.Message).ToArray()));
})
.WithName("DeleteProduct")
.WithOpenApi();

app.MapGet("/catalog/products/{id:guid}", async (Guid id, ISender sender) =>
{
    var product = await sender.Send(new GetProductByIdQuery(id));
    return product is null ? Results.NotFound() : Results.Ok(product);
})
.WithName("GetProductById")
.WithOpenApi();

app.MapGet("/catalog/products", async (int page, int size, string? search, decimal? minPrice, decimal? maxPrice, ISender sender) =>
{
    var products = await sender.Send(new ListProductsQuery(page, size, search, minPrice, maxPrice));
    return Results.Ok(products);
})
.WithName("ListProducts")
.WithOpenApi();

// Ordering endpoints
app.MapPost("/ordering/orders", async (CreateOrderCommand cmd, ISender sender) =>
{
    var result = await sender.Send(cmd);
    return result.IsSuccess
        ? Results.Created($"/ordering/orders/{result.Value}", new { id = result.Value })
        : Results.ValidationProblem(result.Errors.GroupBy(e => e.Key).ToDictionary(g => g.Key, g => g.Select(e => e.Message).ToArray()));
})
.WithName("CreateOrder")
.WithOpenApi();

app.MapGet("/ordering/orders/{id:guid}", async (Guid id, ISender sender) =>
{
    var order = await sender.Send(new GetOrderByIdQuery(id));
    return order is null ? Results.NotFound() : Results.Ok(order);
})
.WithName("GetOrderById")
.WithOpenApi();

app.MapGet("/ordering/orders", async (ISender sender) =>
{
    var orders = await sender.Send(new ListOrdersQuery());
    return Results.Ok(orders);
})
.WithName("ListOrders")
.WithOpenApi();

app.Run();
