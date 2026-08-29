namespace authAPI.Funcionario.DTOs
{
    public class FuncionarioCredenciaisDto
    {
        public required string Name { get; set; }
        public required string Password { get; set; }
        public bool ManterConectado { get; set; }
    }
}
