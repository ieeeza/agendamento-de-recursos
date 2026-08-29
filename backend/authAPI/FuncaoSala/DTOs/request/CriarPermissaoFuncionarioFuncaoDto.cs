using authAPI.FuncaoSala.Enums;

namespace authAPI.FuncaoSala.DTOs.request
{
    public class CriarPermissaoFuncionarioFuncaoDto
    {
        public int FuncaoId { get; set; }

        public EscopoSalaEnum Escopo { get; set; } = EscopoSalaEnum.Especificas;

        public bool PodeVisualizar { get; set; } = true;

        public bool PodeAgendar { get; set; } = false;

        public bool PodeCancelar { get; set; } = false;

        public List<int> SalaIds { get; set; } = [];
    }
}
