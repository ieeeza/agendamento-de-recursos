using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.ReplyMarkups;
using telegram_bot.Interface;

namespace telegram_bot.Services
{
    public class TelegramMensagemService(TelegramBotClient botClient) : ITelegramMensagemServiceInterface
    {
        public async Task<Message> EnviarMensagemVariavelAsync(long chatId, string mensagem, CancellationToken cancellationToken = default)
        {
            return await botClient.SendMessage(chatId, mensagem, cancellationToken: cancellationToken);
        }

        public async Task EnviarMensagemAsync(long chatId, string Mensagem, CancellationToken cancellationToken = default)
        {
            await botClient.SendMessage(chatId, Mensagem, cancellationToken: cancellationToken);
        }

        public async Task EnviarMensagemComMenuAsync(long chatId, string Mensagem, ReplyKeyboardMarkup menu, CancellationToken cancellationToken = default)
        {
            await botClient.SendMessage(chatId, Mensagem, replyMarkup: menu, cancellationToken: cancellationToken);
        }

        public async Task<Message> EnviarMensagemComMenuInlineVariavelAsync(long chatId, string Mensagem, InlineKeyboardMarkup menu, CancellationToken cancellationToken = default)
        {
            return await botClient.SendMessage(chatId, Mensagem, replyMarkup: menu, cancellationToken: cancellationToken);
        }

        public async Task EnviarMensagemComMenuInlineAsync(long chatId, string mensagem, InlineKeyboardMarkup menu, CancellationToken cancellationToken = default)
        {
            await botClient.SendMessage(chatId, mensagem, replyMarkup: menu, cancellationToken: cancellationToken);
        }

        public async Task EditarMensagemAsync(long chatId, int messageId, string mensagem, CancellationToken cancellationToken = default)
        {
            await botClient.EditMessageText(
                chatId: chatId,
                messageId: messageId,
                text: mensagem,
                cancellationToken: cancellationToken
            );
        }

        public async Task EditarMensagemComMenuInlineAsync(long chatId, int messageId, string mensagem, InlineKeyboardMarkup menu, CancellationToken cancellationToken = default)
        {
            await botClient.EditMessageText(
                chatId: chatId,
                messageId: messageId,
                text: mensagem,
                replyMarkup: menu,
                cancellationToken: cancellationToken
            );
        }

        public async Task DeletarMensagemAsync(long chatId, int messageId, CancellationToken cancellationToken = default)
        {
            try
            {
                await botClient.DeleteMessage(chatId, messageId, cancellationToken);
            }
            catch (Telegram.Bot.Exceptions.ApiRequestException ex)
            {
                // Log the exception or handle it as needed
                Console.WriteLine($"Erro ao deletar mensagem: {ex.Message}");
            }

        }
    }
}
