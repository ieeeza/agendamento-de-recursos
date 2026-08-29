using authAPI.Models;
using authAPI.Sala.DTOs;

namespace authAPI.Sala.Interface
{
    public interface ISalaInterface
    {
        Task<ServiceResponse<List<SalaModel>>> BuscarTodasAsSalas();
        Task<ServiceResponse<SalaModel>> CadastrarSalas(SalaModel novaSala);
        Task<ServiceResponse<SalaModel>> AtualizarSala(SalaRequisicaoDto salaRequisicao);
        Task<ServiceResponse<SalaModel>> DeletarSala(string salaNome);
        Task<ServiceResponse<List<SalaModel>>> BuscarSalasDisponiveis(DateOnly data, TimeSpan horarioInicio, TimeSpan horarioFim);
    }
}
