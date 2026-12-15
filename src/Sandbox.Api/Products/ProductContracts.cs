using FluentValidation;

namespace Sandbox.Api.Products;

public sealed record ProductDto(int Id, string Name, decimal Price, int Stock);

public sealed record ProductRequest
{
    public required string Name { get; init; }
    public required decimal Price { get; init; }
    public required int Stock { get; init; }
}

public sealed class ProductRequestValidator : AbstractValidator<ProductRequest>
{
    public ProductRequestValidator()
    {
        RuleFor(p => p.Name).NotEmpty();
        RuleFor(p => p.Price).GreaterThanOrEqualTo(0m);
        RuleFor(p => p.Stock).GreaterThanOrEqualTo(0);
    }
}
