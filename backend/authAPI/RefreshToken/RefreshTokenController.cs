using authAPI.CookiesAuth.Interface;
using authAPI.Models;
using authAPI.RefreshToken.DTOs.response;
using authAPI.RefreshToken.Interface;
using Microsoft.AspNetCore.Mvc;

namespace authAPI.RefreshToken
{
    [Route("api/[controller]")]
    [ApiController]
    public class RefreshTokenController(IRefreshTokenInterface refreshTokenInterface, ICookiesAuthInterface authCookieService) : ControllerBase
    {
        private const string AutoLoginCookieName = "autoLogin";

        [HttpPost("refresh")]
        public async Task<ActionResult<ServiceResponse<RefreshTokenRespostaDto>>> RefreshToken()
        {
            string? refreshToken = Request.Cookies["refreshToken"];

            if (string.IsNullOrEmpty(refreshToken))
                return Unauthorized(new ServiceResponse<RefreshTokenRespostaDto>
                {
                    Dados = null,
                    Mensagem = "Refresh token não fornecido.",
                    Sucesso = false
                });

            ServiceResponse<TokenResponseDto> resultado;

            try
            {
                resultado = await refreshTokenInterface.RefreshToken(refreshToken);
            }
            catch (authAPI.Exceptions.UnauthorizedException ex)
            {
                return Unauthorized(new ServiceResponse<RefreshTokenRespostaDto>
                {
                    Dados = null,
                    Mensagem = ex.Message,
                    Sucesso = false
                });
            }

            if (!resultado.Sucesso || resultado.Dados is null)
                return Unauthorized(new ServiceResponse<RefreshTokenRespostaDto>
                {
                    Dados = null,
                    Mensagem = resultado.Mensagem,
                    Sucesso = resultado.Sucesso
                });

            authCookieService.AdicionarCookiesAutenticacao(
                resultado.Dados.AccessToken,
                resultado.Dados.RefreshToken,
                Request.Cookies[AutoLoginCookieName] == "true"
            );

            return Ok(new ServiceResponse<RefreshTokenRespostaDto>
            {
                Dados = new RefreshTokenRespostaDto
                {
                    ExpiresIn = resultado.Dados.ExpiresIn
                },
                Mensagem = resultado.Mensagem,
                Sucesso = resultado.Sucesso
            });
        }

        [HttpPost("logout")]
        public async Task<ActionResult> Logout()
        {
            string? refreshToken = Request.Cookies["refreshToken"];

            if (!string.IsNullOrEmpty(refreshToken))
                await refreshTokenInterface.Logout(refreshToken);

            authCookieService.RemoverCookiesAutenticacao();

            return Ok();
        }
    }
}
