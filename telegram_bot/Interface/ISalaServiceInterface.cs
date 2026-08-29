using telegram_bot.DTOs.response;
using telegram_bot.Models;

namespace telegram_bot.Interface
{
    public interface ISalaServiceInterface
    {
        Task<ServiceResponse<List<SalaResponseDto>>> ListarSalasAsync(long chatId, CancellationToken cancellationToken = default);
    }
}
