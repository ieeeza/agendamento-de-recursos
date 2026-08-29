using System.Collections.Concurrent;
using telegram_bot.Enums;
using telegram_bot.Interface;
using telegram_bot.Models;

namespace telegram_bot.Services;

public class TelegramContextoService : ITelegramContextoServiceInterface
{
    private readonly ConcurrentDictionary<long, TelegramContextoUsuarioModel> _contextos = new();

    public async Task<TelegramContextoUsuarioModel> ObterOuCriar(long chatId)
    {
        _contextos.TryGetValue(chatId, out TelegramContextoUsuarioModel? contexto);
        contexto ??= new TelegramContextoUsuarioModel
        {
            ChatId = chatId,
            EstadoAutenticacao = EstadoAutenticacaoEnums.PrimeiraMensagem,
            EstadoAgendamento = EstadoAgendamentoSalaEnums.Nenhum,
            SalaNomeSelecionadaAgendamento = string.Empty,
            DescricaoAgendamentoSala = string.Empty,
            DescricaoAgendamentoNotebooks = string.Empty
        };

        return contexto;
    }

    public void Atualizar(TelegramContextoUsuarioModel contexto)
    {
        _contextos[contexto.ChatId] = contexto;
    }

    public void Limpar(long chatId)
    {
        _contextos.TryRemove(chatId, out _);
    }
}
