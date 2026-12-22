namespace FlashEngine.Domain.Interface
{
    public interface IInventoryCache
    {
        Task SetStockAsync(int productId, int stock);
        Task RemoveStockAsync(int productId);
        Task<bool> TryReserveStockAsync(int productId, int quantity);
        Task ReleaseStockAsync(int productId, int quantity);
    }
}
