using FlashEngine.Domain.Model;

namespace FlashEngine.Domain.Repository;

public interface IOutboxMessageRepository
{
    Task<List<OutboxMessage>> GetAllAsync(CancellationToken ct = default);
    Task<OutboxMessage?> GetOutboxMessageByIdAsync(int id, CancellationToken ct = default);
    Task<OutboxMessage> CreateOutboxMessageAsync(OutboxMessage outboxMessage, CancellationToken ct = default);
    Task<bool> DeleteOutboxMessageAsync(int id, CancellationToken ct = default);
}
