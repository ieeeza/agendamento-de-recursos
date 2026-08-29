using telegram_bot.Interface;
using telegram_bot.Models;

namespace telegram_bot.Helpers
{
    public class ResetContextoAgendamentosNotebooks(ITelegramContextoServiceInterface contextoService)
    {
        public async Task Reset(TelegramContextoUsuarioModel contexto)
        {
            contexto.EstadoAgendamentoNotebooks = 0;
            contexto.PatrimoniosNotebooksAgendamentos = [];
            contexto.DataAgendamentosNotebooks = DateOnly.MinValue;
            contexto.HoraInicioAgendamentoNotebooks = TimeOnly.MinValue;
            contexto.HoraFimAgendamentoNotebooks = TimeOnly.MinValue;
            contexto.DescricaoAgendamentoNotebooks = string.Empty;

            contextoService.Atualizar(contexto);
        }
    }
}
