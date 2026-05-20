using JamiyatiSaaS.Domain.Entities;

namespace JamiyatiSaaS.Domain.Interfaces;

public interface IJwtService
{
    string GenerateAccessToken(ApplicationUser user);
    string GenerateRefreshToken();
    int? ValidateToken(string token);
}
