using telegram_bot.Interface;
using telegram_bot.Models;

namespace telegram_bot.Helpers;

public class ResetContextoAgendamentosSala(ITelegramContextoServiceInterface contextoService)
{
    public async Task Reset(TelegramContextoUsuarioModel contexto)
    {
        contexto.EstadoAgendamento = 0;
        contexto.SalaNomeSelecionadaAgendamento = string.Empty;
        contexto.DataAgendamentoSala = DateOnly.MinValue;
        contexto.HoraInicioAgendamentoSala = TimeOnly.MinValue;
        contexto.HoraFimAgendamentoSala = TimeOnly.MinValue;
        contexto.DescricaoAgendamentoSala = string.Empty;

        contextoService.Atualizar(contexto);
    }
}
