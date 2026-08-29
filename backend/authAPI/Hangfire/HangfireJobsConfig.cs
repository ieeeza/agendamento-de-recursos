using authAPI.Hangfire.Interfaces;
using authAPI.Hangfire.Services;
using Hangfire;

namespace authAPI.Hangfire
{
    public static class HangfireJobsConfig
    {
        public static void RegisterRecurringJobs(IServiceProvider services)
        {
            var recurringJobManager = services.GetRequiredService<IRecurringJobManager>();

            recurringJobManager.AddOrUpdate<HangfireEmailService>(
                "agendamento-diario-7am",
                service => service.EnviarRelatorioDeAgendamentosDiario(),
                Cron.Daily(7, 0),
                new RecurringJobOptions
                {
                    TimeZone = TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo"),
                    MisfireHandling = MisfireHandlingMode.Relaxed
                }
            );

            recurringJobManager.AddOrUpdate<HangfireEmailService>(
                "inativa-agendamentos",
                service => service.InativaAgendamento(),
                Cron.Daily(7, 0),
                new RecurringJobOptions
                {
                    TimeZone = TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo"),
                    MisfireHandling = MisfireHandlingMode.Relaxed
                }
            );

            recurringJobManager.AddOrUpdate<IHangfireWatchDogInterface>(
                "token-watchdog",
                service => service.DesabilitarApagarTokensInvalidosExpirados(),
                Cron.Daily(7, 0),
                new RecurringJobOptions
                {
                    TimeZone = TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo"),
                    MisfireHandling = MisfireHandlingMode.Relaxed
                }
            );
        }
    }
}