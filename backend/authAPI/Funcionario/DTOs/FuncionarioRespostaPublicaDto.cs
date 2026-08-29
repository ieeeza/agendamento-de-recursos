namespace authAPI.Funcionario.DTOs
{
    public class FuncionarioRespostaPublicaDto
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public required bool IsAdmin { get; set; }
    }
}
