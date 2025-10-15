using ProductData.Api.Data;
using ProductData.Api.Models;
using ProductData.Api.GraphQL.Inputs;
using Microsoft.EntityFrameworkCore;

namespace ProductData.Api.Services;

public class ProductService
{
    private readonly AppDbContext _context;

    public ProductService(AppDbContext context)
    {
        _context = context;
    }

    //READ all products
    public async Task<IEnumerable<Product>> GetProductsAsync()
    {
        return await _context.Products.AsNoTracking().ToListAsync();
    }

    //CREATE a new product
    public async Task<Product> AddProductAsync(AddProductInput input)
    {
        // 🧩 Basic input validation
        if (input.Price <= 0)
            throw new ArgumentException("Price must be greater than zero.");
        if (string.IsNullOrWhiteSpace(input.Name))
            throw new ArgumentException("Product name cannot be empty.");

        var product = new Product
        {
            Name = input.Name,
            Category = input.Category,
            Price = input.Price,
            Description = input.Description,
            CreatedAt = DateTime.UtcNow
        };

        _context.Products.Add(product);
        await _context.SaveChangesAsync();
        return product;
    }

    //UPDATE an existing product
    public async Task<Product?> UpdateProductAsync(int id, UpdateProductInput input)
    {
        var existing = await _context.Products.FindAsync(id);
        if (existing == null)
            return null;

        if (input.Price <= 0)
            throw new ArgumentException("Price must be greater than zero.");

        existing.Name = input.Name;
        existing.Category = input.Category;
        existing.Price = input.Price;
        existing.Description = input.Description;

        await _context.SaveChangesAsync();
        return existing;
    }

    //DELETE a product
    public async Task<bool> DeleteProductAsync(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null)
            return false;

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();
        return true;
    }
}
