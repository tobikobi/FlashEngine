using FlashEngine.Domain.Model;

namespace FlashEngine.Domain.Repository;

public interface IUserRepository
{
    Task<User?> GetUserAsync(int id, CancellationToken ct = default);
    Task<User?> GetByEmailAsync(string email, CancellationToken ct = default);
    Task<User> CreateUserAsync(User user, CancellationToken ct = default);
    Task<User?> UpdateUserAsync(User user, CancellationToken ct = default);
    Task<bool> DeleteUserAsync(int id, CancellationToken ct = default);
}
