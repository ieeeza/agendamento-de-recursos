using authAPI.FuncionarioFuncoes.DTOs;
using authAPI.Models;

namespace authAPI.FuncionarioFuncoes.Interface
{
    public interface IFuncionarioFuncoesInterface
    {
        Task<ServiceResponse<List<FuncionarioFuncoesModel>>> ListarTodosOsFuncionariosComFuncoesAsync();
        Task<ServiceResponse<List<FuncionarioFuncoesModel>>> ListarFuncoesDoFuncionario(string funcionarioEmail);
        Task<ServiceResponse<string>> AtribuirFuncaoAoFuncionarioAsync(CriarFuncionarioFuncaoDto criarFuncionarioFuncaoDto);
        Task<ServiceResponse<string>> RemoverFuncaoDoFuncionarioAsync(string funcionarioEmail, string funcaoNome);
        Task<ServiceResponse<List<FuncionarioFuncoesModel>>> ListarFuncionariosPelaFuncaoAsync(string funcaoNome);
    }
}