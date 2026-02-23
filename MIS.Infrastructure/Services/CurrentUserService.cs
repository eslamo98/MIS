using Microsoft.AspNetCore.Http;
using MIS.Application.Interfaces.Services;
using MIS.Common.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;

namespace MIS.Infrastructure.Services
{
    public class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CurrentUserService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public long? UserId
        {
            get
            {
                var userIdClaim = _httpContextAccessor.HttpContext?.User?
                    .FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (long.TryParse(userIdClaim, out var userId))
                {
                    return userId;
                }

                return null;
            }
        }

        public string Username => _httpContextAccessor.HttpContext?.User?
            .FindFirst(ClaimTypes.Name)?.Value;

        public string Email => _httpContextAccessor.HttpContext?.User?
            .FindFirst(ClaimTypes.Email)?.Value;

        public bool IsAuthenticated => _httpContextAccessor.HttpContext?.User?.Identity?.IsAuthenticated ?? false;

        public List<string> Roles
        {
            get
            {
                return _httpContextAccessor.HttpContext?.User?
                    .FindAll(ClaimTypes.Role)
                    .Select(c => c.Value)
                    .ToList() ?? new List<string>();
            }
        }

        public List<string> Permissions
        {
            get
            {
                return _httpContextAccessor.HttpContext?.User?
                    .FindAll("permission")
                    .Select(c => c.Value)
                    .ToList() ?? new List<string>();
            }
        }

        public bool HasRole(string role)
        {
            return Roles.Contains(role);
        }

        public bool HasPermission(string permission)
        {
            return Permissions.Contains(permission);
        }

        public string IpAddress
        {
            get
            {
                var ipAddress = _httpContextAccessor.HttpContext?.Connection?.RemoteIpAddress?.ToString();

                // Check for X-Forwarded-For header (proxy/load balancer)
                if (_httpContextAccessor.HttpContext?.Request?.Headers?.ContainsKey("X-Forwarded-For") == true)
                {
                    var forwardedFor = _httpContextAccessor.HttpContext.Request.Headers["X-Forwarded-For"].ToString();
                    if (!string.IsNullOrEmpty(forwardedFor))
                    {
                        ipAddress = forwardedFor.Split(',').FirstOrDefault()?.Trim();
                    }
                }

                return ipAddress ?? "Unknown";
            }
        }
    }
}