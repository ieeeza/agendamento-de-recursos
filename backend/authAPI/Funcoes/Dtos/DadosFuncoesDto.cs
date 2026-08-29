using authAPI.FuncaoSala.Models;
using authAPI.FuncionarioFuncoes;

namespace authAPI.Funcoes.Dtos
{
    public class DadosFuncoesDto
    {
        public required int FuncaoId { get; set; }
        public required List<FuncionarioFuncoesModel> FuncionarioFuncoes { get; set; }
        public required FuncionarioFuncaoSalaPermissaoModel FuncionarioFuncaoSala { get; set; }
    }
}
