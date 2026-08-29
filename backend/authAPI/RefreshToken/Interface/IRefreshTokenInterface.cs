using authAPI.Models;
using authAPI.RefreshToken.DTOs.response;

namespace authAPI.RefreshToken.Interface
{
    public interface IRefreshTokenInterface
    {
        Task<ServiceResponse<TokenResponseDto>> RefreshToken(string refreshToken);
        Task Logout(string refreshToken);
    }
}
