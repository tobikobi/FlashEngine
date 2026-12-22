using FlashEngine.Domain.Model;

namespace FlashEngine.DomainService.Interface;

public interface IProductService
{
    Task<Product?> GetByIdAsync(int id, CancellationToken ct);
    Task<List<Product>> GetAllProductAsync(CancellationToken ct);
    Task<Product> CreateProductAsync(Product product, CancellationToken ct);
    Task<Product?> UpdateProductAsync(Product product, CancellationToken ct);
    Task<bool> DeleteProductAsync(int id, CancellationToken ct);
}
