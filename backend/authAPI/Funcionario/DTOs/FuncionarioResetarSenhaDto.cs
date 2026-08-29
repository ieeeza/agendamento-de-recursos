namespace authAPI.Funcionario.DTOs
{
    public class FuncionarioResetarSenhaDto
    {
        public required string Name { get; set; }
        public required string Token { get; set; }
        public required string Password { get; set; }
    }
}
