using authAPI.FuncaoSala.DTOs.request;
using authAPI.FuncaoSala.DTOs.response;
using authAPI.Models;

namespace authAPI.FuncaoSala.Interface
{
    public interface IFuncionarioFuncaoSalaPermissaoInterface
    {
        Task<ServiceResponse<ListarFuncionarioFuncaoSalaPermissoes>> ObterPermissaoPorFuncaoId(int funcaoId);
        Task<ServiceResponse<CriarPermissaoFuncionarioFuncaoDto>> CriarPermissao(CriarPermissaoFuncionarioFuncaoDto request);
    }
}
