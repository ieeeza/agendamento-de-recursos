using telegram_bot.Models;

namespace telegram_bot.Interface
{
    public interface IAuthApiServiceInterface
    {
        Task<ServiceResponse<TResponse>> GetAsync<TResponse>(
            long chatId,
            string url,
            CancellationToken cancellationToken = default
        );

        Task<ServiceResponse<TResponse>> PostAsync<TRequest, TResponse>(
            long chatId,
            string url,
            TRequest body,
            CancellationToken cancellationToken = default
        );
    }
}
