using Telegram.Bot.Types;
using telegram_bot.DTOs.response;
using telegram_bot.Interface;
using telegram_bot.Mensagem;
using telegram_bot.Models;

namespace telegram_bot.Commands
{
    public class MeusAgendamentosCommand(
        ITelegramMensagemServiceInterface mensagemService,
        IAgendamentosSalaInterface agendamentosSalaService,
        IAgendamentosNotebooksServiceInterface agendamentosNotebooksService,
        ITelegramContextoServiceInterface contextoService
    )
    {
        public async Task Iniciar(Message mensagem)
        {
            long chatId = mensagem.Chat.Id;

            TelegramContextoUsuarioModel contexto = await contextoService.ObterOuCriar(chatId);

            if (contexto.Email == null || contexto.UsuarioId == null)
            {
                await mensagemService.EnviarMensagemAsync(
                    chatId,
                    $"Por favor, faça a autenticação para acessar seus agendamentos."
                );
                return;
            }

            await ListarAgendamentos(mensagem);
        }

        public async Task ListarAgendamentos(Message mensagem)
        {
            ServiceResponse<List<AgendamentosSalaResponseDto>> agendamentosSalaResposta =
                await agendamentosSalaService.ObterAgendamentosSala(mensagem.Chat.Id);

            ServiceResponse<List<AgendamentosNotebooksResponseDto>> agendamentosNotebooksResposta =
                await agendamentosNotebooksService.ObterAgendamentosNotebooks(mensagem.Chat.Id);

            List<AgendamentosSalaResponseDto>? agendamentosSalas = agendamentosSalaResposta.Dados;
            List<AgendamentosNotebooksResponseDto>? agendamentosNotebooks = agendamentosNotebooksResposta.Dados;

            await mensagemService.EnviarMensagemAsync(mensagem.Chat.Id, MessageBuilder.BuildAgendamentosMessage(agendamentosSalas, agendamentosNotebooks));

            if (agendamentosSalaResposta.StatusCode != 200)
            {
                await mensagemService.EnviarMensagemAsync(
                    mensagem.Chat.Id,
                    $"{agendamentosSalaResposta.Mensagem}"
                );
            }
        }
    }
}
