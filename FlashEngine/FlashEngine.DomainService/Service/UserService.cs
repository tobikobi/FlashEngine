using FlashEngine.Domain.Interface;
using FlashEngine.Domain.Model;
using FlashEngine.Domain.Repository;
using FlashEngine.DomainService.Interface;
using System.Reflection.Metadata.Ecma335;
using static FlashEngine.Domain.Enum.Enums;

namespace FlashEngine.DomainService.Service
{
    public class UserService(IUserRepository userRepo, IJwtTokenGenerator jwtGenerator) : IUserService
    {
        public async Task<string> RegisterAsync(string userName, string email, string password, UserRole role = UserRole.Customer, CancellationToken ct = default)
        {
            var existing = await userRepo.GetByEmailAsync(email, ct);
            if (existing is not null)
                throw new InvalidOperationException("Email is already registered.");

            var user = new User
            {
                UserName = userName,
                Email = email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
                Role = role
            };

            await userRepo.CreateUserAsync(user, ct);
            return jwtGenerator.GenerateToken(user);
        }

        public async Task<string> LoginAsync(string email, string password, CancellationToken ct = default)
        {
            var user = await userRepo.GetByEmailAsync(email, ct)
                ?? throw new UnauthorizedAccessException("Invalid email or password.");

            if (!BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
                throw new UnauthorizedAccessException("Invalid email or password.");

            return jwtGenerator.GenerateToken(user);
        }

        public async Task<User?> GetUserAsync(int userId, CancellationToken ct) => await userRepo.GetUserAsync(userId, ct);

    }
}
