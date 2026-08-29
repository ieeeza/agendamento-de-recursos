using authAPI.FuncaoSala.Models;

namespace authAPI.FuncaoSala.Interface
{
    public interface IFuncionarioFuncaoSalaPermissaoRepositoryInterface
    {
        Task<List<FuncionarioFuncaoSalaPermissaoModel>> ObterPermissoesDoFuncionarioPorId(int id);
        Task<FuncionarioFuncaoSalaPermissaoModel?> ObterPermissaoPorFuncaoId(int funcaoId);
        Task CriarPermissao(FuncionarioFuncaoSalaPermissaoModel model);
        Task ChecaSePermissaoSalaJaExistePorFuncaoId(int FuncaoId);
        Task DeletarPermissao(FuncionarioFuncaoSalaPermissaoModel funcaoSalaPermissao);
    }
}
