using telegram_bot.DTOs.request;
using telegram_bot.DTOs.response;
using telegram_bot.Models;

namespace telegram_bot.Interface
{
    public interface IAgendamentosNotebooksServiceInterface
    {
        Task<ServiceResponse<List<AgendamentosNotebooksResponseDto>>> ObterAgendamentosNotebooks(
            long chatId,
            CancellationToken cancellationToken = default
        );

        Task<ServiceResponse<List<AgendamentosNotebooksResponseDto>>> CriarAgendamentosNotebooks(
            long chatId,
            List<AgendamentosNotebooksRequestDto> agendamentosNotebooksRequestDto,
            CancellationToken cancellationToken = default
        );
    }
}
