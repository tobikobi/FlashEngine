using FlashEngine.Domain.Model;

namespace FlashEngine.Domain.Repository;

public interface IProductRepository
{
    Task<List<Product>> GetAllAsync(CancellationToken ct = default);
    Task<Product?> GetProductByIdAsync(int id, CancellationToken ct = default);
    Task<Product> CreateProductAsync(Product product, CancellationToken ct = default);
    Task<Product?> UpdateProductAsync(Product product, CancellationToken ct = default);
    Task<bool> DeleteProductAsync(int id, CancellationToken ct = default);
    Task<bool> DecrementStockAsync(int productId, int quantity, CancellationToken ct =default);
}
