using static FlashEngine.Domain.Enum.Enums;

namespace FlashEngine.Domain.Model
{
    public class Order
    {
        public int OrderId { get; set; }
        public int UserId { get; set; }
        public Dictionary<int, int> ProductQuantities { get; set; } = new Dictionary<int, int>();
        public OrderStatus Status { get; set; }
        public string IdempotencyKey { get; set; } = string.Empty;
        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public DateTime ExpiresAtUtc { get; set; }
    }
}
