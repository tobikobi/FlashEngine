using FlashEngine.Domain.Interface;
using StackExchange.Redis;

namespace FlashEngine.Infrastructure.Cache;

public class RedisInventoryCache(IConnectionMultiplexer redis) : IInventoryCache
{
    private readonly IDatabase _db = redis.GetDatabase();

    // Atomic Lua script: runs as a single indivisible operation inside Redis.
    // Returns 1 if stock was reserved, 0 if out of stock or key missing.
    private const string ReserveScript = """
        local current = tonumber(redis.call('GET', KEYS[1]))
        local requested = tonumber(ARGV[1])
        if current and current >= requested then
            redis.call('DECRBY', KEYS[1], requested)
            return 1
        end
        return 0
        """;

    private static string StockKey(int productId) => $"stock:{productId}";

    public async Task SetStockAsync(int productId, int stock)
    {
        await _db.StringSetAsync(StockKey(productId), stock);
    }

    public async Task RemoveStockAsync(int productId)
    {
        await _db.KeyDeleteAsync(StockKey(productId));
    }

    public async Task<bool> TryReserveStockAsync(int productId, int quantity)
    {
        var result = (int)await _db.ScriptEvaluateAsync(
            ReserveScript,
            keys: [StockKey(productId)],
            values: [quantity]);

        return result == 1;
    }

    public async Task ReleaseStockAsync(int productId, int quantity)
    {
        await _db.StringIncrementAsync(StockKey(productId), quantity);
    }
}