using FlashEngine.Domain.Model;

namespace FlashEngine.Domain.Interface;

public interface IJwtTokenGenerator
{
    string GenerateToken(User user);
}
