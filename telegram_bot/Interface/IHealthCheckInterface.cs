using telegram_bot.Models;

namespace telegram_bot.Interface
{
    public interface IHealthCheckInterface
    {
        Task<ServiceResponse<int>> HealthCheck(CancellationToken cancellationToken = default);
    }
}
