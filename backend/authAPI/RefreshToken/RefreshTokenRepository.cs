using authAPI.DataContext;
using authAPI.RefreshToken.Interface;
using Microsoft.EntityFrameworkCore;
using authAPI.Exceptions;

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

        public async Task RotacionarToken(int currentTokenId, RefreshTokenModel nextToken, DateTime agora)
        {
            await using Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction transaction =
                await context.Database.BeginTransactionAsync();

            int updated = await context.RefreshTokens
                .Where(x => x.Id == currentTokenId && !x.Revoked && !x.Used && x.ExpiresAt > agora)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(x => x.Used, true)
                    .SetProperty(x => x.UsedAt, agora)
                    .SetProperty(x => x.Revoked, true)
                    .SetProperty(x => x.RevokedAt, agora)
                    .SetProperty(x => x.ReasonRevoked, "Rotacionado"));

            if (updated != 1)
                throw new UnauthorizedException("Refresh token expirado, revogado ou já utilizado.");

            context.RefreshTokens.Add(nextToken);
            await context.SaveChangesAsync();

            await context.RefreshTokens
                .Where(x => x.Id == currentTokenId)
                .ExecuteUpdateAsync(setters => setters.SetProperty(x => x.ReplacedByTokenId, nextToken.Id));

            await transaction.CommitAsync();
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
