using authAPI.Models;

namespace authAPI.FuncionarioDados.Interface
{
    public interface IFuncionarioDadosInterface
    {
        Task<ServiceResponse<FuncionarioDadosModel>> GetFuncionarioDataByIdAsync(int funcionarioId);
        Task<ServiceResponse<FuncionarioDadosModel>> UpdateFuncionarioDataAsync(FuncionarioDadosModel funcionarioData);
    }
}
