using LibraryManagementSystem.Application.Security.Dtos;
using LibraryManagementSystem.Domain.Entities.Security;

namespace LibraryManagementSystem.Application.Security.Authentication.Interfaces
{
    public interface IJwtTokenService
    {
        Task<AuthResponseDto> GenerateTokenAsync(User user);
    }
}
