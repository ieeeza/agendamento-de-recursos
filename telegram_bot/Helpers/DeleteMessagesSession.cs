using telegram_bot.Interface;

namespace telegram_bot.Helpers
{
    public class DeleteMessagesSession(ITelegramMensagemServiceInterface telegramMensagemService)
    {
        public void Delete(long chatId, List<int> messagesIds)
        {
            foreach (int messageId in messagesIds)
            {
                telegramMensagemService.DeletarMensagemAsync(chatId, messageId);
            }
        }
    }
}
