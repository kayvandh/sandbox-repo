namespace Sandbox.Api.Products;

public sealed class Product
{
    public int Id { get; private set; }
    public string Name { get; private set; }
    public decimal Price { get; private set; }
    public int Stock { get; private set; }

    public Product(int id, string name, decimal price, int stock)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentOutOfRangeException.ThrowIfNegative(price);
        ArgumentOutOfRangeException.ThrowIfNegative(stock);

        Id = id;
        Name = name.Trim();
        Price = price;
        Stock = stock;
    }

    public ProductDto ToDto() => new(Id, Name, Price, Stock);
}
