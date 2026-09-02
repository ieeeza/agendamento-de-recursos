using authAPI.Exceptions;
using System.Net.Mail;

namespace authAPI.Funcionario.Validadores
{
    public static class ValidarEntradaUnicaFuncionario
    {
        public static Task ValidarEmail(string email, string? allowedEmailDomain = null)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new BadRequestException("Campo email não pode ser nulo");


            if (!MailAddress.TryCreate(email, out MailAddress? parsedEmail) || parsedEmail.Address != email)
                throw new BadRequestException("Informe um endereço de email válido.");

            string normalizedDomain = allowedEmailDomain?.Trim().TrimStart('@') ?? string.Empty;

            if (!string.IsNullOrWhiteSpace(normalizedDomain)
                && !parsedEmail.Host.Equals(normalizedDomain, StringComparison.OrdinalIgnoreCase))
                throw new BadRequestException($"O email deve pertencer ao domínio @{normalizedDomain}.");

            return Task.CompletedTask;
        }

        public static Task ValidarSenha(string senha)
        {
            if (string.IsNullOrWhiteSpace(senha))
                throw new BadRequestException("Campo senha não pode ser nulo");

            if (senha.Length < 8)
                throw new BadRequestException("A senha deve ter pelo menos 8 caracteres.");

            return Task.CompletedTask;
        }

        public static Task ValidarToken(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
                throw new BadRequestException("Campo token não pode ser nulo");

            return Task.CompletedTask;
        }
    }
}
