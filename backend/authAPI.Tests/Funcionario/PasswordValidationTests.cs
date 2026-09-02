using authAPI.Exceptions;
using authAPI.Funcionario.Validadores;

namespace authAPI.Tests.Funcionario;

public class PasswordValidationTests
{
    [Theory]
    [InlineData("")]
    [InlineData("1234567")]
    public async Task ValidarSenha_RejectsWeakPasswords(string password)
    {
        await Assert.ThrowsAsync<BadRequestException>(() => ValidarEntradaUnicaFuncionario.ValidarSenha(password));
    }

    [Fact]
    public async Task ValidarSenha_AcceptsEightCharacters()
    {
        await ValidarEntradaUnicaFuncionario.ValidarSenha("12345678");
    }
}
