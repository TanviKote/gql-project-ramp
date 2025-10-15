namespace ProductData.Api.GraphQL.Inputs;

public record AddProductInput(
    string Name,
    string Category,
    decimal Price,
    string? Description
);
