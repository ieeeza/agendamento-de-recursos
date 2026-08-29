using authAPI.Sala;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace authAPI.FuncaoSala.Models
{
    public class FuncionarioFuncaoSalaPermitidaModel
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int FuncionarioFuncaoSalaPermissaoId { get; set; }

        [JsonIgnore]
        [ForeignKey(nameof(FuncionarioFuncaoSalaPermissaoId))]
        public FuncionarioFuncaoSalaPermissaoModel? PermissaoSala { get; set; }

        [Required]
        public int SalaId { get; set; }

        [ForeignKey(nameof(SalaId))]
        public SalaModel? Sala { get; set; }

        public bool Ativo { get; set; } = true;
    }
}
