namespace ProductData.Api.GraphQL.Inputs;

public record UpdateProductInput(
    int Id,
    string Name,
    string Category,
    decimal Price,
    string? Description
);
