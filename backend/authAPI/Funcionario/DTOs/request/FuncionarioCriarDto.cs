namespace authAPI.Funcionario.DTOs.request
{
    public class FuncionarioCriarDto
    {
        public required string Email { get; set; }
        public required string Password { get; set; }
    }
}
