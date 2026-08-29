using authAPI.Funcionario.Interface;
using authAPI.Tokens.Enums;
using authAPI.Tokens.Interface;
using Microsoft.AspNetCore.WebUtilities;
using System.Security.Cryptography;

namespace authAPI.Funcionario.Helpers
{
    public class TokenHelpers(IFuncionarioRepositoryInterface funcionarioRepository, ITokensRepositoryInterface tokensRepository)
    {
        public static string GerarToken32Digitos()
        {
            return WebEncoders.Base64UrlEncode(RandomNumberGenerator.GetBytes(32));
        }

        public async Task<bool> VerificarTokenFuncionario(string email, string token, TokenPurposeEnum purpose)
        {
            FuncionarioModel? funcionario = await funcionarioRepository.BuscarUsuarioPorEmail(email);
            if (funcionario == null)
                return false;

            if (!await tokensRepository.VerifyIfTokenExistForUser(funcionario.Id, token, purpose))
                return false;

            return true;
        }
    }
}
