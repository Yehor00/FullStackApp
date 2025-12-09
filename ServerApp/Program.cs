using Microsoft.Extensions.Caching.Memory;
using System;
var builder = WebApplication.CreateBuilder(args);

// Allow CORS for development when client runs on a different origin (e.g. localhost:5115)
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.WithOrigins("http://localhost:5115", "https://localhost:7114")
              .AllowAnyHeader()
              .AllowAnyMethod());
});

// Add memory cache to support server-side caching of product lists.
builder.Services.AddMemoryCache();

// Configure JSON output to use camelCase property names (industry standard for many APIs)
builder.Services.ConfigureHttpJsonOptions(opts =>
{
    opts.SerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
    opts.SerializerOptions.PropertyNameCaseInsensitive = true;
});

var app = builder.Build();
// Use a permissive CORS policy so the front-end (possibly served from a different origin during dev)
// can reach the API. This matches the requested configuration.
app.UseCors(policy =>
    policy.AllowAnyOrigin()
          .AllowAnyMethod()
          .AllowAnyHeader());

// Define DTOs so the JSON shape is explicit and testable. Copilot helped suggest a clear product/category DTO and
// the use of IMemoryCache to reduce redundant generation of the same product list.

// Source-of-truth product data (in a real app this would come from a database)
// Source-of-truth product data (in a real app this would come from a database)
ServerApp.Models.ProductDto[] CreateProducts() => new[]
{
    new ServerApp.Models.ProductDto(1, "Laptop", 1200.50, 25, new ServerApp.Models.CategoryDto(101, "Electronics")),
    new ServerApp.Models.ProductDto(2, "Headphones", 50.00, 100, new ServerApp.Models.CategoryDto(102, "Accessories"))
};

// Use caching to reduce server work for frequent requests. Cache duration is short for demo purposes.
app.MapGet("/api/productlist", (IMemoryCache cache) =>
{
    const string cacheKey = "productlist";
    if (!cache.TryGetValue(cacheKey, out ServerApp.Models.ProductDto[]? products))
    {
        products = CreateProducts();

        // cache for 30 seconds
        cache.Set(cacheKey, products, new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(30)
        });
    }

    return Results.Ok(products);
});

// Keep the old route for compatibility (optional) and re-use the same cached data.
app.MapGet("/api/products", (IMemoryCache cache) =>
{
    const string cacheKey = "productlist";
    if (!cache.TryGetValue(cacheKey, out ServerApp.Models.ProductDto[]? products))
    {
        products = CreateProducts();
        cache.Set(cacheKey, products, new MemoryCacheEntryOptions { AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(30) });
    }
    return Results.Ok(products);
});

app.Run();