using DevLancer.Api.Models;

namespace DevLancer.Api.Services
{
    public interface IJwtService
    {
        string GenerateToken(User user);
    }
}
