using telegram_bot.Interface;
using telegram_bot.Models;

namespace telegram_bot.Services
{
    public class HealthCheckService(IApiServiceInterface apiService) : IHealthCheckInterface
    {
        public async Task<ServiceResponse<int>> HealthCheck(CancellationToken cancellationToken = default)
        {
            return await apiService.GetAsync<int>(
                "/api/HealthCheck/health",
                null,
                cancellationToken
                );
        }
    }
}
