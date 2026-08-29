namespace authAPI.Funcionario.DTOs
{
    public class FuncionarioAtualizarDto
    {
        public required bool IsAdmin { get; set; }
        public required bool Ativo { get; set; }
        public required string Admin { get; set; }
    }
}
