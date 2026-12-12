using FlashEngine.Domain.Model;
using FlashEngine.Domain.Repository;
using Microsoft.EntityFrameworkCore;

namespace FlashEngine.Infrastructure.Data.Repository
{
    public class OrderRepository(AppDbContext context) : IOrderRepository
    {
        public async Task<List<Order>> GetAllAsync(CancellationToken ct = default) => await context.Orders.AsNoTracking().ToListAsync(ct);
        public async Task<Order?> GetOrderByIdAsync(int id, CancellationToken ct = default) => await context.Orders.AsNoTracking().FirstOrDefaultAsync(x => x.OrderId == id, ct);
        public async Task<Order> CreateOrderAsync(Order order, CancellationToken ct = default)
        {
            await context.Orders.AddAsync(order, ct);
            await context.SaveChangesAsync(ct);
            return order;
        }
        public async Task<Order?> UpdateOrderAsync(Order order, CancellationToken ct = default)
        {
            var existingOrder = await context.Orders.FirstOrDefaultAsync(x => x.OrderId == order.OrderId, ct);
            if (existingOrder is null)
            {
                return null;
            }
            existingOrder.ProductQuantities = order.ProductQuantities;
            existingOrder.Status = order.Status;
            await context.SaveChangesAsync(ct);
            return existingOrder;
        }
        public async Task<bool> DeleteOrderAsync(int id, CancellationToken ct = default)
        {
            var existingOrder = await context.Orders.FirstOrDefaultAsync(x => x.OrderId == id, ct);
            if (existingOrder is null)
            {
                return false;
            }
            context.Orders.Remove(existingOrder);
            await context.SaveChangesAsync(ct);
            return true;
        }

    }
}
