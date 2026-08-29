using Telegram.Bot.Types;
using telegram_bot.DTOs.request;
using telegram_bot.DTOs.response;
using telegram_bot.Interface;
using telegram_bot.Models;

namespace telegram_bot.Services.AgendamentosSala
{
    public class AgendamentosSalaService(
        IAuthApiServiceInterface authApiService,
        ITelegramContextoServiceInterface telegramContextoService) : IAgendamentosSalaInterface
    {
        public async Task<ServiceResponse<List<AgendamentosSalaResponseDto>>> ObterAgendamentosSala(
            long chatId,
            CancellationToken cancellationToken = default)
        {
            TelegramContextoUsuarioModel contexto = await telegramContextoService.ObterOuCriar(chatId);

            return await authApiService.GetAsync<List<AgendamentosSalaResponseDto>>(
                chatId,
                $"/api/Agendamentos/funcionario/ativos/{contexto.Email}",
                cancellationToken
            );
        }

        public async Task<ServiceResponse<CriarAgendamentoSalaResponseDto>> CriarAgendamento(
            long chatId,
            AgendamentoSalaRequestDto agendamentoSalaRequest,
            CancellationToken cancellationToken = default
        )
        {
            return await authApiService.PostAsync<List<AgendamentoSalaRequestDto>, CriarAgendamentoSalaResponseDto>(
                chatId,
                "/api/CriarAgendamento/agendar",
                [agendamentoSalaRequest],
                cancellationToken
            );
        }
    }
}
