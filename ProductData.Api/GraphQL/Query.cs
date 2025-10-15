using ProductData.Api.Data;
using ProductData.Api.Models;

namespace ProductData.Api.GraphQL;

public class Query
{
    // Fetch all products
    [UseFiltering]
    [UseSorting]
    public IQueryable<Product> GetProducts(AppDbContext context) => context.Products;

    // Fetch a specific product by Id
    public Product? GetProductById(int id, AppDbContext context) =>
        context.Products.FirstOrDefault(p => p.Id == id);
}
