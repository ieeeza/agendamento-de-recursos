using telegram_bot.Enums;
using telegram_bot.Interface;
using telegram_bot.Models;

namespace telegram_bot.Validacoes.DomainServicesValidation
{
    public class ValidateUserIsAutenticated(ITelegramMensagemServiceInterface telegramMensagemService)
    {
        public async Task<bool> ValidateUser(long chatId, TelegramContextoUsuarioModel contexto)
        {
            if (contexto.EstadoAutenticacao != EstadoAutenticacaoEnums.Autenticado)
            {
                await telegramMensagemService.EnviarMensagemAsync(chatId, "Usuário não autenticado.");
                return false;
            }

            return true;
        }
    }
}

