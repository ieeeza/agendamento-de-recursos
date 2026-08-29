namespace authAPI.FuncionarioFuncoes.DTOs
{
    public class CriarFuncionarioFuncaoDto
    {
        public required string EmailFuncionario { get; set; }
        public required string FuncaoNome { get; set; }
        public required string CriadoPorFuncionarioEmail { get; set; }
    }
}
