using telegram_bot.Models;

namespace telegram_bot.Interface
{
    public interface ITelegramContextoServiceInterface
    {
        Task<TelegramContextoUsuarioModel> ObterOuCriar(long chatId);
        void Atualizar(TelegramContextoUsuarioModel contexto);
    }
}
