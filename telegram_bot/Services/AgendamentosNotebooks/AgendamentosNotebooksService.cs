using telegram_bot.DTOs.request;
using telegram_bot.DTOs.response;
using telegram_bot.Interface;
using telegram_bot.Models;

namespace telegram_bot.Services.AgendamentosNotebooks
{
    public class AgendamentosNotebooksService(
        IAuthApiServiceInterface authApiService,
        ITelegramContextoServiceInterface telegramContextoService
    ) : IAgendamentosNotebooksServiceInterface
    {
        public async Task<ServiceResponse<List<AgendamentosNotebooksResponseDto>>> CriarAgendamentosNotebooks(long chatId, List<AgendamentosNotebooksRequestDto> agendamentosNotebooksRequestDto, CancellationToken cancellationToken = default)
        {
            return await authApiService.PostAsync<List<AgendamentosNotebooksRequestDto>, List<AgendamentosNotebooksResponseDto>>(
                chatId,
                "/api/CriarAgendamentosNotebooks/agendar",
                agendamentosNotebooksRequestDto,
                cancellationToken
            );
        }

        public async Task<ServiceResponse<List<AgendamentosNotebooksResponseDto>>> ObterAgendamentosNotebooks(
            long chatId,
            CancellationToken cancellationToken = default)
        {
            TelegramContextoUsuarioModel contexto = await telegramContextoService.ObterOuCriar(chatId);

            return await authApiService.GetAsync<List<AgendamentosNotebooksResponseDto>>(
                chatId,
                $"/api/AgendamentoNotebooks/funcionario/ativos/{contexto.Email}",
                cancellationToken
            );
        }
    }
}
