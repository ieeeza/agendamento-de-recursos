using telegram_bot.DTOs.response;
using telegram_bot.Models;

namespace telegram_bot.Interface
{
    public interface INotebooksInterface
    {
        Task<ServiceResponse<List<NotebooksResponseDto>>> ObterNotebooksDisponiveis(long chatId, CancellationToken cancellationToken = default);
        Task<ServiceResponse<List<NotebooksResponseDto>>> ObterNotebooksDisponiveisAgendamentosDia(long chatId, DateOnly data, TimeOnly horarioIncio, TimeOnly HorarioFim, CancellationToken cancellationToken = default);
    }
}
