using Microsoft.EntityFrameworkCore;
using ProductData.Api.Data;
using ProductData.Api.Models;
using ProductData.Api.GraphQL;
using ProductData.Api.Services;

var builder = WebApplication.CreateBuilder(args); // entry point for the server builder

// 1. Register EF Core with SQLite
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=products.db"));

builder.Services.AddScoped<ProductService>();

// 2. Register GraphQL Server
builder.Services
    .AddGraphQLServer()
    .AddQueryType<Query>()      // for reading data
    .AddMutationType<Mutation>() // for writing data
    .AddFiltering()
    .AddSorting();

var app = builder.Build();

// 3. Ensure database exists and seed sample data
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();

    // Seed initial products if DB is empty
    if (!db.Products.Any())
    {
        db.Products.AddRange(
            new Product { Name = "iPhone 15", Category = "Electronics", Price = 999 },
            new Product { Name = "MacBook Air", Category = "Electronics", Price = 1299 },
            new Product { Name = "T-shirt", Category = "Clothing", Price = 25 }
        );
        db.SaveChanges();
    }
}

// 4. Map GraphQL endpoint
app.MapGraphQL();                     // main endpoint: /graphql
//app.MapBananaCakePop("/graphql/ui");     // opens Banana Cake Pop IDE in browser

// Optional: Root endpoint (sanity check)
app.MapGet("/", () => "Product Data GraphQL API is running!");

app.Run();
