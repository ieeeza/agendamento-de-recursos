using telegram_bot.Interface;
using telegram_bot.Models;

namespace telegram_bot.Services
{
    public class FuncionarioService(IApiServiceInterface apiService) : IFuncionarioServiceInterface
    {
        public async Task<ServiceResponse<FuncionarioModel>> BuscarFuncionarioPorEmail(
            string email,
            string admin,
            string authCookieHeader,
            CancellationToken cancellationToken = default
        )
        {
            string emailParametro = Uri.EscapeDataString(email);
            string adminParametro = Uri.EscapeDataString(admin);

            return await apiService.GetAsync<FuncionarioModel>(
                $"/api/Funcionario/email?email={emailParametro}&admin={adminParametro}",
                authCookieHeader,
                cancellationToken
            );
        }
    }
}
