using System.Collections.Concurrent;
using telegram_bot.Enums;
using telegram_bot.Interface;
using telegram_bot.Models;

namespace telegram_bot.Services;

public class TelegramContextoService : ITelegramContextoServiceInterface
{
    private readonly ConcurrentDictionary<long, TelegramContextoUsuarioModel> _contextos = new();

    public Task<TelegramContextoUsuarioModel> ObterOuCriar(long chatId)
    {
        TelegramContextoUsuarioModel contexto = _contextos.GetOrAdd(chatId, id => new TelegramContextoUsuarioModel
        {
            ChatId = id,
            EstadoAutenticacao = EstadoAutenticacaoEnums.PrimeiraMensagem,
            EstadoAgendamento = EstadoAgendamentoSalaEnums.Nenhum,
            SalaNomeSelecionadaAgendamento = string.Empty,
            DescricaoAgendamentoSala = string.Empty,
            DescricaoAgendamentoNotebooks = string.Empty
        });

        return Task.FromResult(contexto);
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
