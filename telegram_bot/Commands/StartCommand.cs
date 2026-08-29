using Telegram.Bot.Types;
using telegram_bot.Bot;
using telegram_bot.Enums;
using telegram_bot.Interface;
using telegram_bot.Models;

namespace telegram_bot.Commands;

public class StartCommand(
    ITelegramContextoServiceInterface contextoService,
    ITelegramMensagemServiceInterface telegramMensagemService,
    IHealthCheckInterface healthCheckService)
{
    public async Task Executar(Message mensagem)
    {
        TelegramContextoUsuarioModel contexto = await contextoService.ObterOuCriar(mensagem.Chat.Id);

        ServiceResponse<int> respostaHealthCheck = await healthCheckService.HealthCheck();

        if (!respostaHealthCheck.Sucesso || respostaHealthCheck.Dados != 200)
        {
            await telegramMensagemService.EnviarMensagemAsync(
                chatId: mensagem.Chat.Id,
                Mensagem: """
                O serviço de agendamento está temporariamente indisponível. 😔
                Por favor, tente novamente mais tarde.
                """);
            return;
        }

        await telegramMensagemService.EnviarMensagemComMenuAsync(
            chatId: mensagem.Chat.Id,
            Mensagem: """
            Olá! 👋

            Bem-vindo ao bot do Resource Scheduler.
            Ainda estou em desenvolvimento, por isso somente algumas funcionalidades do site estão disponível aqui no chat!

            Para começar, por favor, faça a autenticação para acessar as funcionalidades.
            """,
                menu: Menus.MenuAutenticar()
            );

        contexto.EstadoAutenticacao = EstadoAutenticacaoEnums.EsperandoAutenticacao;
        contexto.EstadoAgendamento = EstadoAgendamentoSalaEnums.Nenhum;
        contextoService.Atualizar(contexto);
    }
}
