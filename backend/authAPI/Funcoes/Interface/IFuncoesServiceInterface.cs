using authAPI.Funcoes.Dtos;
using authAPI.Models;

namespace authAPI.Funcoes.Interface
{
    public interface IFuncoesServiceInterface
    {
        Task<ServiceResponse<List<FuncoesModel>>> BuscarTodasAsFuncoesAsync();
        Task<ServiceResponse<FuncoesModel>> BuscarFuncaoPeloNomeAsync(string nome);
        Task<ServiceResponse<DadosFuncoesDto>> BuscarDadosFuncoes(string funcaoNome);
        Task<ServiceResponse<string>> CriarFuncaoAsync(FuncoesModel novaFuncao);
        Task<ServiceResponse<string>> AtualizarFuncaoAsync(string nome, FuncoesModel funcaoAtualizada);
        Task<ServiceResponse<string>> DeletarFuncaoAsync(int id);
    }
}
