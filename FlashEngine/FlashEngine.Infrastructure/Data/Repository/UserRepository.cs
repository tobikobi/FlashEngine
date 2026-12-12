using FlashEngine.Domain.Model;
using FlashEngine.Domain.Repository;
using Microsoft.EntityFrameworkCore;

namespace FlashEngine.Infrastructure.Data.Repository
{
    public class UserRepository(AppDbContext context) : IUserRepository
    {
        public async Task<User?> GetUserAsync(int id, CancellationToken ct = default) => await context.Users.AsNoTracking().FirstOrDefaultAsync(x => x.UserId == id, ct);
        public async Task<User?> GetByEmailAsync(string email, CancellationToken ct = default) => await context.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Email == email, ct);
        public async Task<User> CreateUserAsync(User user, CancellationToken ct = default)
        {
            await context.Users.AddAsync(user, ct);
            await context.SaveChangesAsync(ct);
            return user;
        }
        public async Task<User?> UpdateUserAsync(User user, CancellationToken ct = default)
        {
            var existingUser = await context.Users.FirstOrDefaultAsync(x => x.UserId == user.UserId, ct);
            if (existingUser is null)
            {
                return null;
            }
            existingUser.UserName = user.UserName;
            await context.SaveChangesAsync(ct);
            return existingUser;
        }
        public async Task<bool> DeleteUserAsync(int id, CancellationToken ct = default)
        {
            var existingUser = await context.Users.FirstOrDefaultAsync(x => x.UserId == id, ct);
            if(existingUser is null)
            {
                return false;
            }
            context.Users.Remove(existingUser);
            await context.SaveChangesAsync(ct);
            return true;
        }
    }
}
