using authAPI.Tokens.Enums;

namespace authAPI.Tokens.Interface
{
    public interface ITokensRepositoryInterface
    {
        Task CreateToken(TokensModel token);
        Task<TokensModel?> GetTokenActiveByUserId(int userId, TokenPurposeEnum purpose);
        Task<bool> VerifyIfTokenExistForUser(int userId, string token, TokenPurposeEnum purpose);
        Task InactivateTokenByUserId(int userId, TokenPurposeEnum purpose);

        Task RevogarTokensExpirados();
        Task ApagarTodosTokensExpirados();
    }
}
