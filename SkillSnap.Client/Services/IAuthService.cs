using SkillSnap.Shared;

namespace SkillSnap.Client.Services
{
    public interface IAuthService
    {
        Task<bool> RegisterAsync(RegisterRequestDto registerRequest);
        Task<TokenResponseDto> LoginAsync(LoginRequestDto loginRequest);
        Task LogoutAsync();
        Task<string> RefreshToken();
    }
}