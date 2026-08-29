using System.ComponentModel.DataAnnotations;

namespace authAPI.FuncionarioFuncoes
{
    public class FuncionarioFuncoesModel
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public required string FuncionarioEmail { get; set; }

        [Required]
        public required string FuncaoNome { get; set; }

        public DateTime CriadoEm { get; set; } = DateTime.UtcNow;

        public required string CriadoPorFuncionarioEmail { get; set; }

        public bool Ativo { get; set; } = true;
    }
}
