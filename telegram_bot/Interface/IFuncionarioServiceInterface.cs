using telegram_bot.Models;

namespace telegram_bot.Interface
{
    public interface IFuncionarioServiceInterface
    {
        Task<ServiceResponse<FuncionarioModel>> BuscarFuncionarioPorEmail(
            string email,
            string admin,
            string authCookieHeader,
            CancellationToken cancellationToken = default
        );
    }
}
