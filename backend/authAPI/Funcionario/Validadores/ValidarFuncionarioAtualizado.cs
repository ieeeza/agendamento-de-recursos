using authAPI.Exceptions;

namespace authAPI.Funcionario.Validadores
{
    public static class ValidarFuncionarioAtualizado
    {
        public static async Task ValidarEntradasFuncionarioAtualizado(FuncionarioModel funcionarioAtualizado, string? allowedEmailDomain = null)
        {
            if (funcionarioAtualizado == null)
                throw new BadRequestException("Funcionario não pode ser nulo");

            await ValidarEntradaUnicaFuncionario.ValidarEmail(funcionarioAtualizado.Name, allowedEmailDomain);
        }
    }
}
