using telegram_bot.DTOs.request;
using telegram_bot.DTOs.response;
using telegram_bot.Models;

namespace telegram_bot.Interface
{
    public interface IAgendamentosSalaInterface
    {
        Task<ServiceResponse<List<AgendamentosSalaResponseDto>>> ObterAgendamentosSala(
            long chatId,
            CancellationToken cancellationToken = default
        );

        Task<ServiceResponse<CriarAgendamentoSalaResponseDto>> CriarAgendamento(
            long chatId,
            AgendamentoSalaRequestDto agendamentoSalaRequest,
            CancellationToken cancellationToken = default
        );
    }
}
