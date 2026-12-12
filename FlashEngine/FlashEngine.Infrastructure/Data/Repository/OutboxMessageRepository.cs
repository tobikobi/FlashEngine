using FlashEngine.Domain.Model;
using FlashEngine.Domain.Repository;
using Microsoft.EntityFrameworkCore;

namespace FlashEngine.Infrastructure.Data.Repository
{
    public class OutboxMessageRepository(AppDbContext context) : IOutboxMessageRepository
    {
        public async Task<List<OutboxMessage>> GetAllAsync(CancellationToken ct = default) => await context.OutboxMessages.AsNoTracking().ToListAsync(ct);
        public async Task<OutboxMessage?> GetOutboxMessageByIdAsync(int id, CancellationToken ct = default) => await context.OutboxMessages.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);
        public async Task<OutboxMessage> CreateOutboxMessageAsync(OutboxMessage outboxMessage, CancellationToken ct = default)
        {
            await context.OutboxMessages.AddAsync(outboxMessage, ct);
            await context.SaveChangesAsync(ct);
            return outboxMessage;
        }
        public async Task<bool> DeleteOutboxMessageAsync(int id, CancellationToken ct = default)
        {
            var existingOutboxMessage = await context.OutboxMessages.FirstOrDefaultAsync(x => x.Id == id, ct);
            if (existingOutboxMessage is null)
            {
                return false;
            }
            context.OutboxMessages.Remove(existingOutboxMessage);
            await context.SaveChangesAsync(ct);
            return true;
        }
    }
}
