using Telegram.Bot.Types;
using Telegram.Bot.Types.ReplyMarkups;

namespace telegram_bot.Interface
{
    public interface ITelegramMensagemServiceInterface
    {
        Task<Message> EnviarMensagemVariavelAsync(long chatId, string mensagem, CancellationToken cancellationToken = default);
        Task EnviarMensagemAsync(long chatId, string Mensagem, CancellationToken cancellationToken = default);
        Task EnviarMensagemComMenuAsync(long chatId, string Mensagem, ReplyKeyboardMarkup menu, CancellationToken cancellationToken = default);
        Task<Message> EnviarMensagemComMenuInlineVariavelAsync(long chatId, string Mensagem, InlineKeyboardMarkup menu, CancellationToken cancellationToken = default);
        Task EnviarMensagemComMenuInlineAsync(long chatId, string mensagem, InlineKeyboardMarkup menu, CancellationToken cancellationToken = default);
        Task EditarMensagemAsync(long chatId, int messageId, string mensagem, CancellationToken cancellationToken = default);
        Task EditarMensagemComMenuInlineAsync(long chatId, int messageId, string mensagem, InlineKeyboardMarkup menu, CancellationToken cancellationToken = default);
        Task DeletarMensagemAsync(long chatId, int messageId, CancellationToken cancellationToken = default);
    }
}
