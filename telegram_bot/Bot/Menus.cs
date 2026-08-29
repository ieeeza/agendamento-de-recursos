using Telegram.Bot.Types.ReplyMarkups;

using telegram_bot.DTOs.response;

namespace telegram_bot.Bot;

public static class Menus
{
    public static ReplyKeyboardMarkup MenuAutenticar()
    {
        return new ReplyKeyboardMarkup(
        [

            ["🔐 Entrar"],
        ])
        {
            ResizeKeyboard = true,
            IsPersistent = true,
            InputFieldPlaceholder = "Selecione uma opção"
        };
    }

    public static ReplyKeyboardMarkup MenuPrincipal()
    {
        return new ReplyKeyboardMarkup(
        [

            ["📅 Meus agendamentos"],
            ["🏠 Agendar sala", "💻 Agendar Notebook"],
            ["❌ Cancelar"]
        ])
        {
            ResizeKeyboard = true,
            IsPersistent = true,
            InputFieldPlaceholder = "Selecione uma opção"
        };
    }

    public static InlineKeyboardMarkup MenuSalas(IEnumerable<SalaResponseDto> salas)
    {
        IEnumerable<IEnumerable<InlineKeyboardButton>> linhas = salas
            .Select(sala => InlineKeyboardButton.WithCallbackData(
                sala.SalaName,
                $"agendar_sala:{sala.SalaName}"
            ))
            .Chunk(2);

        return new InlineKeyboardMarkup(linhas);
    }

    public static InlineKeyboardMarkup SuporteSom(IEnumerable<bool> som)
    {
        IEnumerable<IEnumerable<InlineKeyboardButton>> linhas = som
            .Select(suporte => InlineKeyboardButton.WithCallbackData(
                suporte ? "Sim" : "Não",
                $"suporte_som:{suporte}"
            ))
            .Chunk(2);

        return new InlineKeyboardMarkup(linhas);
    }

    public static InlineKeyboardMarkup ConfirmarAgendamentoSala(IEnumerable<bool> confirmcao)
    {
        IEnumerable<IEnumerable<InlineKeyboardButton>> linhas = confirmcao
            .Select(decisao => InlineKeyboardButton.WithCallbackData(
                decisao ? "Sim" : "Não",
                $"confirmar_agendamento_sala:{decisao}"
            ))
            .Chunk(2);

        return new InlineKeyboardMarkup(linhas);
    }

    public static InlineKeyboardMarkup MenuNotebooks(IEnumerable<NotebooksResponseDto> notebooks, IReadOnlyCollection<string> patrimoniosSelecionados)
    {
        HashSet<string> selecionados = patrimoniosSelecionados.ToHashSet(StringComparer.OrdinalIgnoreCase);

        List<IEnumerable<InlineKeyboardButton>> linhas = [.. notebooks
            .Select(notebook => InlineKeyboardButton.WithCallbackData(
                $"{(selecionados.Contains(notebook.Patrimonio) ? "✅" : "⬜")} {notebook.Patrimonio}",
                $"toggle_notebook:{notebook.Patrimonio}"
            ))
            .Chunk(2)
            .Cast<IEnumerable<InlineKeyboardButton>>()];

        linhas.Add(
        [
            InlineKeyboardButton.WithCallbackData(
                "Confirmar seleção",
                "confirmar_notebooks"
            )
        ]);

        linhas.Add(
        [
            InlineKeyboardButton.WithCallbackData(
                "Limpar",
                "limpar_notebooks"
            ),
            InlineKeyboardButton.WithCallbackData(
                "Cancelar",
                "cancelar_notebooks"
            )
        ]);

        return new InlineKeyboardMarkup(linhas);
    }

    public static InlineKeyboardMarkup ConfirmarAgendamentoNotebook(IEnumerable<bool> confirmacao)
    {
        IEnumerable<IEnumerable<InlineKeyboardButton>> linhas = confirmacao
            .Select(decisao => InlineKeyboardButton.WithCallbackData(
                decisao ? "Sim" : "Não",
                $"confirmar_agendamento_notebook:{decisao}"
            ))
            .Chunk(2);
        return new InlineKeyboardMarkup(linhas);
    }
}
