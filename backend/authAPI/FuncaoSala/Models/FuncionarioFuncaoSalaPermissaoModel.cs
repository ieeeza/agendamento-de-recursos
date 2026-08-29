using authAPI.FuncaoSala.Enums;
using authAPI.Funcoes;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace authAPI.FuncaoSala.Models
{
    public class FuncionarioFuncaoSalaPermissaoModel
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int FuncaoId { get; set; }

        [ForeignKey(nameof(FuncaoId))]
        public FuncoesModel? Funcao { get; set; }

        public EscopoSalaEnum Escopo { get; set; } = EscopoSalaEnum.Especificas;

        public bool PodeVisualizar { get; set; } = true;

        public bool PodeAgendar { get; set; } = false;

        public bool PodeCancelar { get; set; } = false;

        public bool Ativo { get; set; } = true;

        public List<FuncionarioFuncaoSalaPermitidaModel> SalasPermitidas { get; set; } = [];
    }
}
