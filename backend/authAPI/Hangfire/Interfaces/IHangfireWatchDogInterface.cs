namespace authAPI.Hangfire.Interfaces
{
    public interface IHangfireWatchDogInterface
    {
        Task DesabilitarApagarTokensInvalidosExpirados();
    }
}
