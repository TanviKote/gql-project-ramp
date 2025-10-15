using ProductData.Api.Models;
using ProductData.Api.GraphQL.Inputs;
using ProductData.Api.Services;

namespace ProductData.Api.GraphQL;

public class Mutation
{
    private readonly ProductService _service;

    public Mutation(ProductService service)
    {
        _service = service;
    }

    public Task<Product> AddProduct(AddProductInput input) =>
        _service.AddProductAsync(input);

    public Task<Product?> UpdateProduct(int id, UpdateProductInput  input) =>
        _service.UpdateProductAsync(id, input);

    public Task<bool> DeleteProduct(int id) =>
        _service.DeleteProductAsync(id);
}
