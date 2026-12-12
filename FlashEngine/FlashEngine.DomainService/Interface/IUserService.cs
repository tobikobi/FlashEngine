using FlashEngine.Domain.Model;
using static FlashEngine.Domain.Enum.Enums;

namespace FlashEngine.DomainService.Interface;

public interface IUserService
{
    Task<string> RegisterAsync(string userName, string email, string password, UserRole role = UserRole.Customer, CancellationToken ct = default);
    Task<string> LoginAsync(string email, string password, CancellationToken ct = default);
    Task<User?> GetUserAsync(int userId, CancellationToken ct = default);
}
