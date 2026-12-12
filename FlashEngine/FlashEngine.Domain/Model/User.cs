using static FlashEngine.Domain.Enum.Enums;

namespace FlashEngine.Domain.Model
{
    public class User
    {
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public UserRole Role { get; set; } = UserRole.Customer;
        public string PasswordHash { get; set; } = string.Empty;
    }
}
