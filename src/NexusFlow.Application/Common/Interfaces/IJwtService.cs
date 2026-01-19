using NexusFlow.Domain.Entities;

namespace NexusFlow.Application.Common.Interfaces;

public interface IJwtService
{
    string GenerateAccessToken(User user);
    string GenerateRefreshToken();
    DateTime GetTokenExpiration();
    Guid? ValidateToken(string token);
}
