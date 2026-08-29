using telegram_bot.DTOs.response;
using telegram_bot.Interface;
using telegram_bot.Models;

namespace telegram_bot.Services.RefreshToken
{
    public class RefreshTokenService(IApiServiceInterface apiService)
    {
        public async Task<ServiceResponse<RefreshTokenResponse>> RefreshToken(
            string authCookieHeader,
            CancellationToken cancellationToken = default
        )
        {
            return await apiService.PostAsync<RefreshTokenResponse>(
                "/api/RefreshToken/refresh",
                authCookieHeader,
                cancellationToken
            );
        }
    }
}
