using ProductInventory.Api.Models;

namespace ProductInventory.Api.Repositories;

public class InMemoryProductRepository : IProductRepository
{
    private readonly object _lock = new();
    private readonly List<Product> _products = new();
    private int _nextId = 1;

    public Task<Product?> GetByIdAsync(int id)
    {
        // Låser listen mens vi leser fra den.
        lock (_lock)
        {
            // Går gjennom produktene ett om gangen.
            foreach (Product product in _products)
            {
                if (product.Id == id)
                {
                    // Returnerer en kopi når ID-en stemmer.
                    return Task.FromResult<Product?>(Clone(product));
                }
            }

            // Returnerer null hvis produktet ikke finnes.
            return Task.FromResult<Product?>(null);
        }
    }
    private static Product Clone(Product source)
    {
        // Lager et nytt produkt med de samme verdiene.
        return new Product
        {
            Id = source.Id,
            Name = source.Name,
            Category = source.Category,
            Price = source.Price,
            StockQuantity = source.StockQuantity
        };
    }
}