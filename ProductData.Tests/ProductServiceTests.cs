using Xunit;
using ProductData.Api.Services;
using ProductData.Api.Data;
using ProductData.Api.Models;
using ProductData.Api.GraphQL.Inputs;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

public class ProductServiceTests
{
    private ProductService CreateService(string dbName)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        var context = new AppDbContext(options);
        return new ProductService(context);
    }

    //1. Add Product
    [Fact]
    public async Task AddProductAsync_ShouldAddNewProduct()
    {
        var service = CreateService("AddProductTest");
        var input = new AddProductInput("Test Product", "Electronics", 199.99m, "A sample product");

        var result = await service.AddProductAsync(input);

        Assert.NotNull(result);
        Assert.Equal("Test Product", result.Name);
        Assert.Equal("Electronics", result.Category);
        Assert.True(result.Id > 0);
    }

    //2. Add Product with invalid price
    [Fact]
    public async Task AddProductAsync_ShouldThrowException_WhenPriceIsInvalid()
    {
        var service = CreateService("InvalidPriceTest");
        var input = new AddProductInput("Invalid Product", "Misc", 0, "Invalid price");

        var exception = await Assert.ThrowsAsync<ArgumentException>(() => service.AddProductAsync(input));

        Assert.Equal("Price must be greater than zero.", exception.Message);
    }

    //3. Get all products
    [Fact]
    public async Task GetProductsAsync_ShouldReturnAllProducts()
    {
        var service = CreateService("GetProductsTest");
        await service.AddProductAsync(new AddProductInput("P1", "Cat1", 100, null));
        await service.AddProductAsync(new AddProductInput("P2", "Cat2", 200, null));

        var products = await service.GetProductsAsync();

        Assert.NotEmpty(products);
        Assert.Equal(2, System.Linq.Enumerable.Count(products));
    }

    //4. Update existing product
    [Fact]
    public async Task UpdateProductAsync_ShouldUpdateExistingProduct()
    {
        var service = CreateService("UpdateProductTest");
        var added = await service.AddProductAsync(new AddProductInput("Old Name", "Cat1", 100, null));

        var updateInput = new UpdateProductInput(added.Id, "New Name", "Cat2", 150, "Updated product");
        var updated = await service.UpdateProductAsync(added.Id, updateInput);

        Assert.NotNull(updated);
        Assert.Equal("New Name", updated.Name);
        Assert.Equal("Cat2", updated.Category);
        Assert.Equal(150, updated.Price);
    }

    //5. Update non-existing product
    [Fact]
    public async Task UpdateProductAsync_ShouldReturnNull_WhenProductDoesNotExist()
    {
        var service = CreateService("UpdateNonExistingTest");
        var input = new UpdateProductInput(999, "Ghost", "None", 50, "Not found");

        var result = await service.UpdateProductAsync(999, input);

        Assert.Null(result);
    }

    //6. Delete existing product
    [Fact]
    public async Task DeleteProductAsync_ShouldDeleteExistingProduct()
    {
        var service = CreateService("DeleteProductTest");
        var added = await service.AddProductAsync(new AddProductInput("Delete Me", "Cat1", 99.99m, null));

        var result = await service.DeleteProductAsync(added.Id);

        Assert.True(result);
    }

    //7. Delete non-existing product
    [Fact]
    public async Task DeleteProductAsync_ShouldReturnFalse_WhenProductDoesNotExist()
    {
        var service = CreateService("DeleteNonExistingTest");

        var result = await service.DeleteProductAsync(12345);

        Assert.False(result);
    }
}
