using System.Threading.Tasks;
using RMS.BLL.DTOs;

namespace RMS.BLL.Services
{
    public interface IAuthService
    {
        Task<AuthResultDto> LoginAsync(LoginDto dto);
        Task<AuthResultDto> LoginWithGoogleAsync(string email, string fullName, string avatarUrl, string userAgent, string ipAddress);
        Task<AuthResultDto> VerifyLoginOtpAsync(VerifyOtpDto dto, string userAgent, string ipAddress);
        Task<AuthResultDto> RegisterAsync(RegisterDto dto);
        Task<AuthResultDto> VerifyRegisterOtpAsync(VerifyOtpDto dto);
        Task<AuthResultDto> RefreshTokenAsync(string refreshToken, string userAgent, string ipAddress);
        AuthResultDto Logout(string refreshToken);
        Task<AuthResultDto> ForgotPasswordAsync(ForgotPasswordDto dto);
        AuthResultDto ResetPassword(ResetPasswordDto dto);
        Task<AuthResultDto> RequestChangePasswordOtpAsync(int userId);
        AuthResultDto ChangePassword(int userId, ChangePasswordDto dto);
    }
}
