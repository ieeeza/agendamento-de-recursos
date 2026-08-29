using telegram_bot.DTOs.request;
using telegram_bot.DTOs.response;
using telegram_bot.Interface;
using telegram_bot.Models;
using telegram_bot.Validacoes.AutenticarValidacao;

namespace telegram_bot.Services;

public class AutenticarService(IApiServiceInterface apiService)
{
    public async Task<ServiceResponse<FuncionarioRespostaDto>> Autenticar(
        AutenticarRequestDto usuario,
        CancellationToken cancellationToken = default
    )
    {
        string? erro = AutenticarValidator.Validar(usuario);

        if (erro is not null)
        {
            return new ServiceResponse<FuncionarioRespostaDto>
            {
                Sucesso = false,
                Mensagem = erro
            };
        }

        return await apiService.PostAsync<AutenticarRequestDto, FuncionarioRespostaDto>(
            "/api/Funcionario/login",
            usuario,
            null,
            cancellationToken
        );
    }

    public async Task<ServiceResponse<FuncionarioRespostaDto>> AutenticarCodigo6Digitos(
        string email,
        string codigo,
        string? authCookieHeader,
        CancellationToken cancellationToken = default
    )
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return new ServiceResponse<FuncionarioRespostaDto>
            {
                Sucesso = false,
                Mensagem = "E-mail de autenticação não encontrado. Faça login novamente."
            };
        }

        if (string.IsNullOrWhiteSpace(codigo))
        {
            return new ServiceResponse<FuncionarioRespostaDto>
            {
                Sucesso = false,
                Mensagem = "Informe o código de 6 dígitos."
            };
        }

        return await apiService.GetAsync<FuncionarioRespostaDto>(
            $"/api/Funcionario/verificar-integridade/{Uri.EscapeDataString(email)}/{Uri.EscapeDataString(codigo)}",
            authCookieHeader,
            cancellationToken
        );
    }
}
