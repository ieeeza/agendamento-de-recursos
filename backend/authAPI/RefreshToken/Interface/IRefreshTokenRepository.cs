namespace authAPI.RefreshToken.Interface
{
    public interface IRefreshTokenRepository
    {
        Task CriarRefreshToken(RefreshTokenModel refreshToken);
        Task<RefreshTokenModel?> BuscarPorHash(string tokenHash);
        Task RevogarTokensAtivosDoFuncionario(int funcionarioId, string motivo);
        Task AtualizarToken(RefreshTokenModel token);
        Task RotacionarToken(int currentTokenId, RefreshTokenModel nextToken, DateTime agora);
    }
}
