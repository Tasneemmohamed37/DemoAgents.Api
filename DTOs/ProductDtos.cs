namespace DemoAgents.Api.DTOs;

public record CreateProductRequest(string Name, string? Description, decimal Price, int Quantity);

public record UpdateProductRequest(string Name, string? Description, decimal Price, int Quantity);

public record ProductResponse(int Id, string Name, string? Description, decimal Price, int Quantity, DateTime CreatedAt, DateTime? UpdatedAt);
