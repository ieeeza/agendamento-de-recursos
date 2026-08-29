using authAPI.FuncaoSala.Enums;

namespace authAPI.FuncaoSala.DTOs.response
{
    public class ListarFuncionarioFuncaoSalaPermissoes
    {
        public int Id { get; set; }

        public int FuncaoId { get; set; }

        public EscopoSalaEnum Escopo { get; set; }

        public bool PodeVisualizar { get; set; }

        public bool PodeAgendar { get; set; }

        public bool PodeCancelar { get; set; }

        public bool Ativo { get; set; }

        public List<int> SalaIds { get; set; } = [];
    }
}
