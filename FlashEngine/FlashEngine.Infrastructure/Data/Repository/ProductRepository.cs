using FlashEngine.Domain.Model;
using FlashEngine.Domain.Repository;
using Microsoft.EntityFrameworkCore;

namespace FlashEngine.Infrastructure.Data.Repository
{
    public class ProductRepository(AppDbContext context) : IProductRepository
    {
        public async Task<List<Product>> GetAllAsync(CancellationToken ct = default) => await context.Products.AsNoTracking().ToListAsync(ct);

        public async Task<Product?> GetProductByIdAsync(int id, CancellationToken ct = default) => await context.Products.AsNoTracking().FirstOrDefaultAsync(x => x.ProductId == id, ct);

        public async Task<Product> CreateProductAsync(Product product, CancellationToken ct = default)
        {
            await context.Products.AddAsync(product, ct);
            await context.SaveChangesAsync(ct);
            return product;
        }

        public async Task<Product?> UpdateProductAsync(Product product, CancellationToken ct = default)
        {
            var existingProduct = await context.Products.FirstOrDefaultAsync(x => x.ProductId == product.ProductId, ct);
            if (existingProduct is null)
            {
                return null;
            }
            existingProduct.ProductName = product.ProductName;
            existingProduct.ProductPrice = product.ProductPrice;
            await context.SaveChangesAsync(ct);
            return existingProduct;
        }
    }
}
