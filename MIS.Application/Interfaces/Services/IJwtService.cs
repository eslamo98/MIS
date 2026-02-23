using MIS.Domain.Entities;
using System.Security.Claims;

namespace MIS.Application.Interfaces.Services
{
    /// <summary>
    /// JWT Token Service Interface
    /// </summary>
    public interface IJwtService
    {
        string GenerateAccessToken(User user, List<string> roles, List<string> permissions);
        string GenerateRefreshToken();
        ClaimsPrincipal ValidateToken(string token);
        long? GetUserIdFromToken(string token);
    }

    /// <summary>
    /// Current authenticated user service
    /// </summary>
    public interface ICurrentUserService
    {
        long? UserId { get; }
        string Username { get; }
        string Email { get; }
        bool IsAuthenticated { get; }
        List<string> Roles { get; }
        List<string> Permissions { get; }
        bool HasRole(string role);
        bool HasPermission(string permission);
        string IpAddress { get; }
    }
}