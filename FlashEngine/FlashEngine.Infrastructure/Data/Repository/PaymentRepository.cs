using FlashEngine.Domain.Model;
using FlashEngine.Domain.Repository;
using Microsoft.EntityFrameworkCore;

namespace FlashEngine.Infrastructure.Data.Repository
{
    public class PaymentRepository(AppDbContext context) : IPaymentRepository
    {
        public async Task<List<Payment>> GetAllAsync(CancellationToken ct = default) => await context.Payments.AsNoTracking().ToListAsync(ct);
        public async Task<Payment?> GetPaymentByIdAsync(int id, CancellationToken ct = default) => await context.Payments.AsNoTracking().FirstOrDefaultAsync(x => x.PaymentId == id, ct);
        public async Task<Payment> CreatePaymentAsync(Payment payment, CancellationToken ct = default)
        {
            await context.Payments.AddAsync(payment, ct);
            await context.SaveChangesAsync(ct);
            return payment;
        }
        public async Task<Payment?> UpdatePaymentAsync(Payment payment, CancellationToken ct = default)
        {
            var existingPayment = await context.Payments.FirstOrDefaultAsync(x => x.PaymentId == payment.PaymentId, ct);
            if (existingPayment is null)
            {
                return null;
            }
            existingPayment.OrderId = payment.OrderId;
            existingPayment.Amount = payment.Amount;
            await context.SaveChangesAsync(ct);
            return existingPayment;
        }
        public async Task<bool> DeletePaymentAsync(int id, CancellationToken ct = default)
        {
            var existingPayment = await context.Payments.FirstOrDefaultAsync(x => x.PaymentId == id, ct);
            if (existingPayment is null)
            {
                return false;
            }
            context.Payments.Remove(existingPayment);
            await context.SaveChangesAsync(ct);
            return true;
        }
    }
}
