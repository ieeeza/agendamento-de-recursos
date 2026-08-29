using authAPI.Hangfire.Interfaces;
using authAPI.Tokens.Interface;

namespace authAPI.Hangfire.Services
{
    public class HangfireWatchDogService(ILogger<IHangfireWatchDogInterface> logger, ITokensRepositoryInterface tokensRepository) : IHangfireWatchDogInterface
    {
        public async Task DesabilitarApagarTokensInvalidosExpirados()
        {
            await tokensRepository.RevogarTokensExpirados();
            await tokensRepository.ApagarTodosTokensExpirados();

            logger.LogInformation(
                "TokenWatchdog executado."
            );
        }
    }
}
