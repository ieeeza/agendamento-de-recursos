using telegram_bot.DTOs.response;
using telegram_bot.Enums;
using telegram_bot.Interface;
using telegram_bot.Models;
using telegram_bot.Services.RefreshToken;

namespace telegram_bot.Services;

public class AuthApiService(
    IApiServiceInterface apiService,
    RefreshTokenService refreshTokenService,
    ITelegramContextoServiceInterface contextoService
) : IAuthApiServiceInterface
{
    public async Task<ServiceResponse<TResponse>> GetAsync<TResponse>(
        long chatId,
        string url,
        CancellationToken cancellationToken = default
    )
    {
        TelegramContextoUsuarioModel contexto = await contextoService.ObterOuCriar(chatId);

        if (string.IsNullOrWhiteSpace(contexto.AuthCookieHeader))
            return UsuarioNaoAutenticado<TResponse>();

        ServiceResponse<TResponse> response = await apiService.GetAsync<TResponse>(
            url,
            contexto.AuthCookieHeader,
            cancellationToken
        );

        AtualizarCookiesSeNecessario(contexto, response);

        if (response.StatusCode != 401)
            return response;

        bool sessaoRenovada = await TentarRenovarSessao(contexto, cancellationToken);

        if (!sessaoRenovada)
            return SessaoExpirada<TResponse>();

        ServiceResponse<TResponse> segundaTentativa = await apiService.GetAsync<TResponse>(
            url,
            contexto.AuthCookieHeader,
            cancellationToken
        );

        AtualizarCookiesSeNecessario(contexto, segundaTentativa);

        return segundaTentativa;
    }

    public async Task<ServiceResponse<TResponse>> PostAsync<TRequest, TResponse>(
        long chatId,
        string url,
        TRequest body,
        CancellationToken cancellationToken = default
    )
    {
        TelegramContextoUsuarioModel contexto = await contextoService.ObterOuCriar(chatId);

        if (string.IsNullOrWhiteSpace(contexto.AuthCookieHeader))
            return UsuarioNaoAutenticado<TResponse>();

        ServiceResponse<TResponse> response = await apiService.PostAsync<TRequest, TResponse>(
            url,
            body,
            contexto.AuthCookieHeader,
            cancellationToken
        );

        AtualizarCookiesSeNecessario(contexto, response);

        if (response.StatusCode != 401)
            return response;

        bool sessaoRenovada = await TentarRenovarSessao(contexto, cancellationToken);

        if (!sessaoRenovada)
            return SessaoExpirada<TResponse>();

        ServiceResponse<TResponse> segundaTentativa =
            await apiService.PostAsync<TRequest, TResponse>(
                url,
                body,
                contexto.AuthCookieHeader,
                cancellationToken
            );

        AtualizarCookiesSeNecessario(contexto, segundaTentativa);

        return segundaTentativa;
    }

    private async Task<bool> TentarRenovarSessao(
        TelegramContextoUsuarioModel contexto,
        CancellationToken cancellationToken
    )
    {
        if (string.IsNullOrWhiteSpace(contexto.AuthCookieHeader))
            return false;

        ServiceResponse<RefreshTokenResponse> refreshResponse =
            await refreshTokenService.RefreshToken(
                contexto.AuthCookieHeader,
                cancellationToken
            );

        if (!refreshResponse.Sucesso ||
            string.IsNullOrWhiteSpace(refreshResponse.AuthCookieHeader))
        {
            LimparSessao(contexto);

            return false;
        }

        contexto.AuthCookieHeader = refreshResponse.AuthCookieHeader;

        contextoService.Atualizar(contexto);

        return true;
    }

    private void AtualizarCookiesSeNecessario<TResponse>(
        TelegramContextoUsuarioModel contexto,
        ServiceResponse<TResponse> response
    )
    {
        if (string.IsNullOrWhiteSpace(response.AuthCookieHeader))
            return;

        contexto.AuthCookieHeader = response.AuthCookieHeader;
        contextoService.Atualizar(contexto);
    }

    private void LimparSessao(TelegramContextoUsuarioModel contexto)
    {
        contexto.AuthCookieHeader = null;
        contexto.EstadoAutenticacao = EstadoAutenticacaoEnums.PrimeiraMensagem;
        contexto.EstadoAgendamento = EstadoAgendamentoSalaEnums.Nenhum;

        contextoService.Atualizar(contexto);
    }

    private static ServiceResponse<TResponse> UsuarioNaoAutenticado<TResponse>()
    {
        return new ServiceResponse<TResponse>
        {
            Sucesso = false,
            Mensagem = "Você precisa fazer login primeiro."
        };
    }

    private static ServiceResponse<TResponse> SessaoExpirada<TResponse>()
    {
        return new ServiceResponse<TResponse>
        {
            Sucesso = false,
            Mensagem = "Sua sessão expirou. Faça login novamente."
        };
    }
}
