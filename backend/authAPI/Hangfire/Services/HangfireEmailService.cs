using authAPI.AgendamentosDispositivosDiversos;
using authAPI.AgendamentosDispositivosDiversos.Interface;
using authAPI.AgendamentosNotebooks;
using authAPI.AgendamentosNotebooks.Interface;
using authAPI.AgendamentosNotebooksDesejado;
using authAPI.AgendamentosNotebooksDesejado.Interface;
using authAPI.AgendamentosSala;
using authAPI.AgendamentosSala.Interface;
using authAPI.AgendamentosSalaDesejado.Interface;
using authAPI.Email;
using Hangfire;
using static authAPI.AgendamentosNotebooksDesejado.EnumsNotebooks;

namespace authAPI.Hangfire.Services
{
    public class HangfireEmailService(
        IAgendamentosNotebooksRepository notebooksAgendamentosRepository,
        IAgendamentosRepository agendamentosRepository,
        IAgendamentosDispositivosDiversosRepository agendamentosDispositivosDiversosRepository,
        EmailService emailService,
        IAgendamentosSalaDesejadoInterface agendamentosSalaDesejado,
        IAgendamentosNotebooksDesejadoRepositoryInterface agendamentosNotebooksDesejadoRepository
    )
    {
        [AutomaticRetry(Attempts = 0)]
        public async Task EnviarRelatorioDeAgendamentosDiario()
        {
            await emailService.EnviarRelatorioAgendamentosNotebookAdministradores();
            await emailService.EnviarRelatorioAgendamentosComSuporteAudiovisual();
            await emailService.EnviarRelatorioAgendamentosRecursoMonitorado();
        }

        [AutomaticRetry(Attempts = 0)]
        public async Task InativaAgendamento()
        {
            List<AgendamentosNotebooksModel> agendamentosNotebooksDia = await notebooksAgendamentosRepository.BuscarAgendamentosNotebookParaInativarDia();
            List<AgendamentosNotebooksModel> agendamentosNotebooksEntrega = await notebooksAgendamentosRepository.BuscarAgendamentosNotebookParaInativarEntrega();
            List<AgendamentosNotebooksModel> agendamentosNotebooksParaDesativar = [.. agendamentosNotebooksDia, .. agendamentosNotebooksEntrega];

            List<AgendamentosModel> agendamentos = await agendamentosRepository.BuscarAgendamentosAtivosDia();
            List<AgendamentosDispositivosDiversosModel> agendamentosDispositivosDiversos =
                await agendamentosDispositivosDiversosRepository.BuscarAgendamentosDispositivosDiversosParaInativar();

            await notebooksAgendamentosRepository.InativarAgendamento(agendamentosNotebooksParaDesativar);
            await agendamentosRepository.InativarAgendamentos(agendamentos);
            await agendamentosDispositivosDiversosRepository.InativarAgendamentos(agendamentosDispositivosDiversos);
            await agendamentosSalaDesejado.InativarAgendamentoDesejadoAsync();

            DateOnly hoje = DateOnly.FromDateTime(DateTime.Now);
            List<AgendamentosNotebooksDesejadoModel> notebooksDesejadosExpirados =
                [.. (await agendamentosNotebooksDesejadoRepository.ObterAgendamentosNotebooksDesejadoAsync()).Where(a => a.Data < hoje)];

            foreach (AgendamentosNotebooksDesejadoModel agendamento in notebooksDesejadosExpirados)
            {
                agendamento.Ativo = false;
                agendamento.Status = StatusDesseAgendamentoNotebook.Expirado;
                await agendamentosNotebooksDesejadoRepository.DeletarAgendamentoNotebookDesejadoAsync(agendamento);
            }
        }
    }
}
