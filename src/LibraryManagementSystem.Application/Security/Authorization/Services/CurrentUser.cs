using LibraryManagementSystem.Domain.Shared.Abstractions;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace LibraryManagementSystem.Application.Security.Authorization.Services
{
    public class CurrentUser : ICurrentUser
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CurrentUser(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        private ClaimsPrincipal? User => _httpContextAccessor.HttpContext?.User;

        public Guid? UserId =>
            Guid.TryParse(User?.FindFirstValue(ClaimTypes.NameIdentifier), out var userId)
                ? userId
                : null;

        public string? UserName => User?.Identity?.Name;

        public string? Email => User?.FindFirstValue(ClaimTypes.Email);

        public IEnumerable<string> Roles =>
            User?.FindAll(ClaimTypes.Role).Select(r => r.Value) ?? Enumerable.Empty<string>();

        public bool IsAuthenticated => User?.Identity?.IsAuthenticated ?? false;

    }
}

