using telegram_bot.Models;

namespace telegram_bot.Interface
{
    public interface IApiServiceInterface
    {
        Task<ServiceResponse<TResponse>> PostAsync<TRequest, TResponse>(
            string url,
            TRequest body,
            string? authCookieHeader = null,
            CancellationToken cancellationToken = default
        );

        Task<ServiceResponse<TResponse>> PostAsync<TResponse>(
            string url,
            string? authCookieHeader = null,
            CancellationToken cancellationToken = default
        );

        Task<ServiceResponse<TResponse>> GetAsync<TResponse>(
            string url,
            string? authCookieHeader = null,
            CancellationToken cancellationToken = default
        );

        Task<ServiceResponse<T>?> LerServiceResponse<T>(
            HttpResponseMessage response,
            CancellationToken cancellationToken
        );
    }
}
