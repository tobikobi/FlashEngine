using FlashEngine.Domain.Model;

namespace FlashEngine.Domain.Repository;

public interface IOrderRepository
{
    Task<List<Order>> GetAllAsync(CancellationToken ct = default);
    Task<Order?> GetOrderByIdAsync(int id, CancellationToken ct = default);
    Task<Order> CreateOrderAsync(Order order, CancellationToken ct = default);
    Task<Order?> UpdateOrderAsync(Order order, CancellationToken ct = default);
    Task<bool> DeleteOrderAsync(int id, CancellationToken ct = default);
}
