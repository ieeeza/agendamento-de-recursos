using authAPI.Exceptions;
using authAPI.Funcionario;
using authAPI.Funcionario.Interface;
using authAPI.Jwt;
using authAPI.Models;
using authAPI.RefreshToken.DTOs.response;
using authAPI.RefreshToken.Interface;

namespace authAPI.RefreshToken
{
    public class RefreshTokenService(
        IRefreshTokenRepository refreshTokenRepository,
        IFuncionarioRepositoryInterface funcionarioRepository,
        JwtService jwtService
    ) : IRefreshTokenInterface
    {
        readonly DateTime agora = DateTime.UtcNow;

        public async Task<ServiceResponse<TokenResponseDto>> RefreshToken(string refreshToken)
        {
            string refreshTokenHash = jwtService.GerarHashToken(refreshToken);

            RefreshTokenModel currentToken = await refreshTokenRepository.BuscarPorHash(refreshTokenHash)
                ?? throw new UnauthorizedException("Refresh token inválido.");

            if (currentToken.Revoked || currentToken.ExpiresAt <= agora)
                throw new UnauthorizedException("Refresh token expirado ou revogado.");

            //if (currentToken.Used)
            //{
            //    Opcional, mas recomendado:
            //     revogar todos os refresh tokens ativos desse funcionário
            //     porque pode indicar tentativa de reutilização de token antigo.
            //    throw new UnauthorizedException("Refresh token já utilizado.");
            //}

            FuncionarioModel funcionario = await funcionarioRepository.BuscarUsuarioPorID(currentToken.FuncionarioId)
                ?? throw new UnauthorizedException("Usuário não encontrado.");

            if (!funcionario.Ativo)
                throw new UnauthorizedException("Acesso negado. Funcionário inativo.");

            string newAccessToken = jwtService.GerarWebToken(funcionario);
            string newRefreshToken = jwtService.GerarRefreshToken();

            RefreshTokenModel nextToken = new()
            {
                FuncionarioId = funcionario.Id,
                TokenHash = jwtService.GerarHashToken(newRefreshToken),
                ExpiresAt = jwtService.GetRefreshTokenExpiration(),
                CreatedAt = agora
            };

            currentToken.Used = true;
            currentToken.UsedAt = agora;
            currentToken.Revoked = true;
            currentToken.RevokedAt = agora;
            currentToken.ReasonRevoked = "Rotacionado";

            await refreshTokenRepository.CriarRefreshToken(nextToken);

            currentToken.ReplacedByTokenId = nextToken.Id;

            await refreshTokenRepository.AtualizarToken(currentToken);

            return new ServiceResponse<TokenResponseDto>
            {
                Dados = new TokenResponseDto
                {
                    AccessToken = newAccessToken,
                    RefreshToken = newRefreshToken,
                    ExpiresIn = jwtService.GetExpiresInSeconds()
                },
                Mensagem = "Token atualizado com sucesso.",
                Sucesso = true,
            };
        }
        public async Task Logout(string refreshToken)
        {
            string refreshTokenHash = jwtService.GerarHashToken(refreshToken);

            RefreshTokenModel? token = await refreshTokenRepository.BuscarPorHash(refreshTokenHash);

            if (token is not null)
            {
                token.Revoked = true;
                token.RevokedAt = DateTime.UtcNow;
                token.ReasonRevoked = "Logout";

                await refreshTokenRepository.AtualizarToken(token);
            }
        }
    }

}
