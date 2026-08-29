using telegram_bot.DTOs.request;

namespace telegram_bot.Validacoes.AutenticarValidacao;

public static class AutenticarValidator
{
    public static string? Validar(AutenticarRequestDto? usuario)
    {
        if (usuario is null)
            return "Dados de autenticação inválidos.";

        if (string.IsNullOrWhiteSpace(usuario.Name))
            return "Informe seu e-mail.";

        if (string.IsNullOrWhiteSpace(usuario.Password))
            return "Informe sua senha.";

        return null;
    }
}