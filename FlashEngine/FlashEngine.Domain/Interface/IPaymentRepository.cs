using FlashEngine.Domain.Model;

namespace FlashEngine.Domain.Repository;

public interface IPaymentRepository
{
    Task<List<Payment>> GetAllAsync(CancellationToken ct = default);
    Task<Payment?> GetPaymentByIdAsync(int id, CancellationToken ct = default);
    Task<Payment> CreatePaymentAsync(Payment payment, CancellationToken ct = default);
    Task<Payment?> UpdatePaymentAsync(Payment payment, CancellationToken ct = default);
    Task<bool> DeletePaymentAsync(int id, CancellationToken ct = default);
}
