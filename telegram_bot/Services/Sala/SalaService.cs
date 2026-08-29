using telegram_bot.DTOs.response;
using telegram_bot.Interface;
using telegram_bot.Models;

namespace telegram_bot.Services.Sala
{
    public class SalaService(IAuthApiServiceInterface authApiService) : ISalaServiceInterface
    {
        public async Task<ServiceResponse<List<SalaResponseDto>>> ListarSalasAsync(long chatId, CancellationToken cancellationToken = default)
        {
            return await authApiService.GetAsync<List<SalaResponseDto>>(
                chatId,
                $"/api/Sala",
                cancellationToken
            );
        }
    }
}
