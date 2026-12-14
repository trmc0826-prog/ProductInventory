using ProductInventory.Api.Models;

namespace ProductInventory.Api.Repositories;

public interface IProductRepository
{
    Task<List<Product>> GetAllAsync();
    Task<Product?> GetByIdAsync(int id);

    Task<Product> CreateAsync(Product product);

    Task<Product?> UpdateAsync(int id, Product product);


    Task<Product?> PatchStockQuantityAsync(int id, int stockQuantity);

    Task<bool> DeleteAsync(int id);
}