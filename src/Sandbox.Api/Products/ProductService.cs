namespace Sandbox.Api.Products;

public interface IProductService
{
    ProductDto[] GetAll();
    ProductDto? GetById(int id);
    ProductDto Create(ProductRequest request);
    bool Update(int id, ProductRequest request);
    bool Delete(int id);
}

public sealed class ProductService : IProductService
{
    private readonly Lock _gate = new();
    private readonly Dictionary<int, Product> _products = new();
    private int _nextId = 1;

    public ProductService()
    {
        Create(new() { Name = "Notebook", Price = 4.50m, Stock = 30 });
        Create(new() { Name = "Ballpoint pen", Price = 1.25m, Stock = 100 });
        Create(new() { Name = "Desk lamp", Price = 24.99m, Stock = 8 });
        Create(new() { Name = "Stapler", Price = 7.95m, Stock = 15 });
        Create(new() { Name = "Pencil case", Price = 5.00m, Stock = 20 });
    }

    public ProductDto[] GetAll()
    {
        lock (_gate)
        {
            return _products.Values.Select(p => p.ToDto()).ToArray();
        }
    }

    public ProductDto? GetById(int id)
    {
        lock (_gate)
        {
            return _products.GetValueOrDefault(id)?.ToDto();
        }
    }

    public ProductDto Create(ProductRequest request)
    {
        lock (_gate)
        {
            var product = new Product(_nextId++, request.Name, request.Price, request.Stock);
            _products.Add(product.Id, product);
            return product.ToDto();
        }
    }

    public bool Update(int id, ProductRequest request)
    {
        lock (_gate)
        {
            if (!_products.ContainsKey(id)) return false;

            _products[id] = new Product(id, request.Name, request.Price, request.Stock);
            return true;
        }
    }

    public bool Delete(int id)
    {
        lock (_gate)
        {
            return _products.Remove(id);
        }
    }
}
