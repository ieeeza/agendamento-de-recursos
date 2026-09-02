using authAPI.Funcionario.Interface;
using authAPI.Tokens.Enums;
using authAPI.Tokens.Interface;
using Microsoft.AspNetCore.WebUtilities;
using System.Security.Cryptography;
using authAPI.Jwt;

namespace authAPI.Funcionario.Helpers
{
    public class TokenHelpers(
        IFuncionarioRepositoryInterface funcionarioRepository,
        ITokensRepositoryInterface tokensRepository,
        JwtService jwtService)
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

            string tokenHash = jwtService.GerarHashToken(token);
            if (!await tokensRepository.VerifyIfTokenExistForUser(funcionario.Id, tokenHash, purpose))
                return false;

            return true;
        }
    }
}
