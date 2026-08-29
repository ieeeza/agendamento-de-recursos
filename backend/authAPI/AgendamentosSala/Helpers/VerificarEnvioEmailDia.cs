using authAPI.Email;

namespace authAPI.AgendamentosSala.Helpers
{
    public class VerificarEnvioEmailDia(EmailService emailService, IConfiguration configuration)
    {
        public async Task EnviarEmailAgendamentoDiaLabInformatica(List<AgendamentosModel> agendamentos)
        {
            string monitoredRoomName = configuration["Application:Reporting:LabRoomName"] ?? "IT Lab";
            List<AgendamentosModel> agendamentosDoDiaLab = [.. agendamentos.Where(a => a.SalaName == monitoredRoomName)];

            if (agendamentosDoDiaLab.Count > 0)
            {
                await emailService.EnviarRelatorioAgendamentosRecursoMonitorado();
            }
        }

        public async Task EnviarEmailAgendamentoDiaSuporteSom(List<AgendamentosModel> agendamentos)
        {
            List<AgendamentosModel> agendamentosDoDiaSuporteSom = [.. agendamentos.Where(a => (a.Som && a.Data == DateOnly.FromDateTime(DateTime.Now)))];

            if (agendamentosDoDiaSuporteSom.Count > 0)
            {
                await emailService.EnviarRelatorioAgendamentosComSuporteAudiovisual();
            }
        }
    }
}
