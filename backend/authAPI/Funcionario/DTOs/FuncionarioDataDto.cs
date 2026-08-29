namespace authAPI.Funcionario.DTOs
{
    public class FuncionarioDataDto
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public bool IsAdmin { get; set; }
        public string? Funcao { get; set; }
        public bool EmailVerified { get; set; }
        public bool Ativo { get; set; } = true;
        public DateTime DataCriacao { get; set; }
        public DateTime DataAlteracao { get; set; }
    }
}