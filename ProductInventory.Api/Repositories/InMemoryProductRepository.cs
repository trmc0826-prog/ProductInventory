using ProductInventory.Api.Models;

namespace ProductInventory.Api.Repositories;

public class InMemoryProductRepository : IProductRepository
{
    private readonly object _lock = new();
    private readonly List<Product> _products = new();
    private int _nextId = 1;

    // Constructor
    public InMemoryProductRepository()
    {

        // _ c# tool for å private felt som tilhører klasser.
        _products.Add(new Product
        {
            Id = _nextId++,
            Name = "Playstation 5",
            Category = "Gaming",
            Price = 6499m,
            StockQuantity = 0
        });
        _products.Add(new Product
        {
            Id = _nextId++,
            Name = "LG OLED C5 55",
            Category = "TV",
            Price = 12999,
            StockQuantity = 4
        });
        _products.Add(new Product
        {
            Id = _nextId++,
            Name = "Samsung Galaxy S26",
            Category = "Mobile",
            Price = 6499m,
            StockQuantity = 22
        });
        _products.Add(new Product
        {
            Id = _nextId++,
            Name = "Logitech G502",
            Category = "Gaming",
            Price = 6499m,
            StockQuantity = 9
        });
        _products.Add(new Product
        {
            Id = _nextId++,
            Name = "JBL BAR 500 2.1",
            Category = "Audio",
            Price = 2190m,
            StockQuantity = 5
        });
    }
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

    // Task - henter alle produkter fra repository - kopierer og returnerer en liste med produktene.
    public Task<List<Product>> GetAllAsync()
    {
        lock (_lock)
        {
            List<Product> copies = new();

            foreach (Product product in _products)
            {
                copies.Add(Clone(product));
            }
            return Task.FromResult(copies);
        }
    }

    // Private metode - tar inn et produkt (source) - lager en kopi med samme verdier.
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