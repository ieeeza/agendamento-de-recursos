using authAPI.DataContext;
using authAPI.Tokens.Enums;
using authAPI.Tokens.Interface;
using Microsoft.EntityFrameworkCore;

namespace authAPI.Tokens
{
    public class TokensRepository(ApplicationDbContext context) : ITokensRepositoryInterface
    {
        public async Task ApagarTodosTokensExpirados()
        {
            List<TokensModel> tokens = await context.Tokens.Where(x => x.IsExpired).ToListAsync();
            context.Tokens.RemoveRange(tokens);
            await context.SaveChangesAsync();
        }

        public async Task CreateToken(TokensModel token)
        {
            context.Tokens.Add(token);
            await context.SaveChangesAsync();
        }

        public async Task<TokensModel?> GetTokenActiveByUserId(int userId, TokenPurposeEnum purpose)
        {
            return await context.Tokens
                .Where(t => t.UserId == userId && t.Purpose == purpose && !t.IsExpired)
                .OrderByDescending(t => t.Id)
                .FirstOrDefaultAsync();
        }

        public async Task InactivateTokenByUserId(int userId, TokenPurposeEnum purpose)
        {
            List<TokensModel> tokens = await context.Tokens
                .Where(t => t.UserId == userId && t.Purpose == purpose && !t.IsExpired)
                .ToListAsync();

            if (tokens.Count > 0)
            {
                foreach (TokensModel token in tokens)
                    token.IsExpired = true;

                context.Tokens.UpdateRange(tokens);
                await context.SaveChangesAsync();
            }
        }

        public async Task RevogarTokensExpirados()
        {
            DateTime agora = DateTime.UtcNow;

            await context.Tokens.Where(t => t.TokenExpiration <= agora)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(t => t.IsExpired, true)
            );
        }

        public async Task<bool> VerifyIfTokenExistForUser(int userId, string token, TokenPurposeEnum purpose)
        {
            return await context.Tokens.AnyAsync(t =>
                t.UserId == userId &&
                t.Token == token &&
                t.Purpose == purpose &&
                !t.IsExpired &&
                t.TokenExpiration >= DateTime.UtcNow);
        }
    }
}
