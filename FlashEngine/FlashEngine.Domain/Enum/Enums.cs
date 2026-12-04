namespace FlashEngine.Domain.Enum
{
    public class Enums
    {
        public enum OrderStatus
        {
            Reserved,
            Confirmed,
            Expired,
            Failed,
            Fulfulled
        };

        public enum PaymentStatus
        {
            Pending,
            Succeeded,
            Failed
        };

        public enum UserRole
        {
            Customer,
            Admin
        };
    }
}
