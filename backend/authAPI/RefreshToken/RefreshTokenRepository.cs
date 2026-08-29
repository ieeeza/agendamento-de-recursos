using authAPI.DataContext;
using authAPI.RefreshToken.Interface;
using Microsoft.EntityFrameworkCore;

namespace authAPI.RefreshToken
{
    public class RefreshTokenRepository(ApplicationDbContext context) : IRefreshTokenRepository
    {
        public async Task CriarRefreshToken(RefreshTokenModel refreshToken)
        {
            context.RefreshTokens.Add(refreshToken);
            await context.SaveChangesAsync();
        }
        public async Task<RefreshTokenModel?> BuscarPorHash(string tokenHash)
        {
            return await context.RefreshTokens.FirstOrDefaultAsync(x => x.TokenHash == tokenHash);
        }
        public async Task AtualizarToken(RefreshTokenModel token)
        {
            context.RefreshTokens.Update(token);
            await context.SaveChangesAsync();
        }

        public async Task RevogarTokensAtivosDoFuncionario(int funcionarioId, string motivo)
        {
            List<RefreshTokenModel> tokensAtivos = [.. context.RefreshTokens.Where(
                x => x.FuncionarioId == funcionarioId && !x.Revoked)];

            foreach (RefreshTokenModel token in tokensAtivos)
            {
                token.Revoked = true;
                token.RevokedAt = DateTime.UtcNow;
                token.ReasonRevoked = motivo;

                context.RefreshTokens.Update(token);
            }

            await context.SaveChangesAsync();
        }
    }
}
