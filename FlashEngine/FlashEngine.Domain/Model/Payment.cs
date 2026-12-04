using static FlashEngine.Domain.Enum.Enums;

namespace FlashEngine.Domain.Model
{
    public class Payment
    {
        public int PaymentId { get; set; }
        public int OrderId { get; set; }
        public PaymentStatus Status { get; set; }
        public decimal Amount { get; set; }
    }
}
