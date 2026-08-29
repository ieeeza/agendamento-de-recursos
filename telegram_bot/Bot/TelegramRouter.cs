using Telegram.Bot;
using Telegram.Bot.Types;
using telegram_bot.Enums;
using telegram_bot.Helpers;
using telegram_bot.Interface;
using telegram_bot.Models;
using telegram_bot.Wrappers;

namespace telegram_bot.Bot;

public class TelegramRouter(
    ITelegramContextoServiceInterface contextoService,
    ITelegramMensagemServiceInterface telegramMensagemService,
    CommandsWrapper commandsWrapper,
    TelegramBotClient botClient,
    ResetContextoAgendamentosNotebooks resetContextoAgendamentosNotebooks,
    ResetContextoAgendamentosSala resetContextoAgendamentos
)
{
    public async Task RotearMensagem(Message mensagem)
    {
        if (mensagem.Text is null)
            return;

        TelegramContextoUsuarioModel contexto = await contextoService.ObterOuCriar(mensagem.Chat.Id);
        string texto = mensagem.Text.Trim();

        switch (contexto.EstadoAutenticacao)
        {
            case EstadoAutenticacaoEnums.PrimeiraMensagem:
                await commandsWrapper.StartCommand.Executar(mensagem);

                if (texto == "🔐 Entrar")
                    await commandsWrapper.AutenticarCommand.Iniciar(mensagem);

                return;

            case EstadoAutenticacaoEnums.EsperandoAutenticacao:
                if (texto == "🔐 Entrar")
                {
                    await commandsWrapper.AutenticarCommand.Iniciar(mensagem);
                    return;
                }

                await telegramMensagemService.EnviarMensagemComMenuAsync(
                    mensagem.Chat.Id,
                    "Selecione a opção Entrar para iniciar a autenticação.",
                    menu: Menus.MenuAutenticar()
                );
                return;

            case EstadoAutenticacaoEnums.AguardandoEmail:
                await commandsWrapper.AutenticarCommand.ReceberEmail(mensagem, contexto);
                return;

            case EstadoAutenticacaoEnums.AguardandoSenha:
                await commandsWrapper.AutenticarCommand.ReceberSenha(mensagem, contexto);
                return;

            case EstadoAutenticacaoEnums.AguardandoValidacaoEmail:
                await commandsWrapper.AutenticarCommand.AguardarValidacaoEmail(mensagem, contexto);
                return;

            case EstadoAutenticacaoEnums.AguardandoCodigo6Digitos:
                await commandsWrapper.AutenticarCommand.ReceberCodigo6Digitos(mensagem, contexto);
                return;

            case EstadoAutenticacaoEnums.Autenticado:
                break;

            default:
                contexto.EstadoAutenticacao = EstadoAutenticacaoEnums.PrimeiraMensagem;
                contexto.EstadoAgendamento = EstadoAgendamentoSalaEnums.Nenhum;
                contextoService.Atualizar(contexto);

                await commandsWrapper.StartCommand.Executar(mensagem);
                return;
        }

        if (texto == "❌ Cancelar")
        {
            contexto.EstadoAgendamento = EstadoAgendamentoSalaEnums.Nenhum;
            contexto.EstadoAgendamentoNotebooks = EstadoAgendamentoNotebooksEnums.Nenhum;

            await resetContextoAgendamentos.Reset(contexto);
            await resetContextoAgendamentosNotebooks.Reset(contexto);

            contextoService.Atualizar(contexto);

            await telegramMensagemService.EnviarMensagemComMenuAsync(
                mensagem.Chat.Id,
                "Operação cancelada.",
                menu: Menus.MenuPrincipal()
            );
            return;
        }

        if (contexto.EstadoAgendamento != EstadoAgendamentoSalaEnums.Nenhum)
        {
            await commandsWrapper.AgendarSalaCommand.Rotear(mensagem, contexto);
            return;
        }

        if (contexto.EstadoAgendamentoNotebooks != EstadoAgendamentoNotebooksEnums.Nenhum)
        {
            await commandsWrapper.AgendarNotebookCommand.Rotear(mensagem, contexto);
            return;
        }

        switch (texto)
        {
            case "📅 Meus agendamentos":
                await commandsWrapper.MeusAgendamentosCommand.Iniciar(mensagem);
                return;

            case "🏠 Agendar sala":
                await commandsWrapper.AgendarSalaCommand.Iniciar(mensagem);
                return;

            case "💻 Agendar Notebook":
                await commandsWrapper.AgendarNotebookCommand.Iniciar(mensagem);
                return;

            default:
                await telegramMensagemService.EnviarMensagemComMenuAsync(
                    mensagem.Chat.Id,
                    "Não entendi essa opção. Por favor use as opções disponíveis no menu de comandos",
                    menu: Menus.MenuPrincipal()
                );
                return;
        }
    }

    public async Task RotearUpdate(Update update)
    {
        if (update.CallbackQuery is null)
            return;

        var callback = update.CallbackQuery;

        await botClient.AnswerCallbackQuery(callback.Id);

        if (callback.Data?.StartsWith("agendar_sala:") == true)
        {
            await commandsWrapper.AgendarSalaCommand.SelecionarSala(callback);
            return;
        }

        if (callback.Data?.StartsWith("suporte_som:") == true)
        {
            await commandsWrapper.AgendarSalaCommand.SelecionarSuporteSom(callback);
            return;
        }

        if (callback.Data?.StartsWith("confirmar_agendamento_sala:") == true)
        {
            await commandsWrapper.AgendarSalaCommand.LidarAgendamentoSala(callback);
            return;
        }

        if (callback.Data?.StartsWith("toggle_notebook:") == true)
        {
            await commandsWrapper.AgendarNotebookCommand.SelecionarNotebook(callback);
            return;
        }

        if (callback.Data == "confirmar_notebooks")
        {
            await commandsWrapper.AgendarNotebookCommand.ConfirmarSelecaoNotebooks(callback);
            return;
        }

        if (callback.Data == "limpar_notebooks")
        {
            await commandsWrapper.AgendarNotebookCommand.LimparSelecaoNotebooks(callback);
            return;
        }

        if (callback.Data == "cancelar_notebooks")
        {
            await commandsWrapper.AgendarNotebookCommand.CancelarSelecaoNotebooks(callback);
            return;
        }

        if (callback.Data?.StartsWith("confirmar_agendamento_notebook:") == true)
        {
            await commandsWrapper.AgendarNotebookCommand.LidarAgendamentoNotebooks(callback);
            return;
        }

        if (callback.Message is not null)
        {
            await telegramMensagemService.EnviarMensagemAsync(
                callback.Message.Chat.Id,
                "Essa opção não é mais válida."
            );
        }
    }
}
