using authAPI.DataContext;
using authAPI.FuncaoSala.Models;

namespace authAPI.FuncaoSala.Interface
{
    public interface IFuncionarioFuncaoSalaPermitidaRepositoryInterface
    {
        Task<List<FuncionarioFuncaoSalaPermitidaModel>> ObterSalasPorFuncionarioPermissaoId(int id);
    }
}
