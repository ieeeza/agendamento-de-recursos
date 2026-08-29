using authAPI.Exceptions;
using authAPI.Funcionario.DTOs.request;

namespace authAPI.Funcionario.Validadores
{
    public static class ValidarNovoFuncionario
    {
        public static async Task ValidarEntradasNovoFuncionario(FuncionarioCriarDto novoFuncionario, string? allowedEmailDomain = null)
        {
            if (novoFuncionario == null)
                throw new BadRequestException("O funcionário não pode ser nulo.");

            await ValidarEntradaUnicaFuncionario.ValidarEmail(novoFuncionario.Email, allowedEmailDomain);
            await ValidarEntradaUnicaFuncionario.ValidarSenha(novoFuncionario.Password);
        }
    }
}
