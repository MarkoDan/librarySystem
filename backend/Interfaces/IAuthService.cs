using backend.DTOs;

namespace backend.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDTO> RegisterAsync(UserRegisterDTO registerDTO);
        Task<AuthResponseDTO> LoginAsync(LoginDTO loginDTO);
        Task<AuthResponseDTO> RefreshTokenAsync(RefreshTokenDTO refreshTokenDTO);
        Task<bool> ConfirmEmailAsync(string userId, string token);
        Task<bool> ForgotPasswordAsync(string email);
        Task<bool> ResetPasswordAsync(ResetPasswordDTO resetPasswordDTO);
        Task<bool> LogoutAsync(string userId);
    }
}