using FlashEngine.Domain.Interface;
using FlashEngine.Domain.Model;
using FlashEngine.Domain.Repository;
using FlashEngine.DomainService.Interface;

namespace FlashEngine.DomainService.Service;

public class ProductService(IProductRepository productRepository, IInventoryCache inventoryCache) : IProductService
{
    public async Task<Product?> GetByIdAsync(int id, CancellationToken ct) => await productRepository.GetProductByIdAsync(id);
    public async Task<List<Product>> GetAllProductAsync(CancellationToken ct) => await productRepository.GetAllAsync(ct);
    public async Task<Product> CreateProductAsync(Product product, CancellationToken ct)
    {
        if (product.ProductStock < 0)
            throw new Exception(message: "Stock cannot be 0.");
        if(product.SaleEndUtc <= product.SaleStartUtc)
            throw new Exception(message: "SaleEnd date should be greater than SaleStart date.");

        var created = await productRepository.CreateProductAsync(product, ct);
        await inventoryCache.SetStockAsync(created.ProductId, created.ProductStock);
        return created;
    }

    public async Task<Product?> UpdateProductAsync(Product product, CancellationToken ct)
    {
        var updated = await productRepository.UpdateProductAsync(product, ct);
        if (updated is not null)
            await inventoryCache.SetStockAsync(updated.ProductId, updated.ProductStock);
        return updated;
    }

    public async Task<bool> DeleteProductAsync(int id, CancellationToken ct){
        var deleted = await productRepository.DeleteProductAsync(id, ct);
        if (deleted)
            await inventoryCache.RemoveStockAsync(id);
        return deleted;
    }

}
