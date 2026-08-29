using authAPI.Models;

namespace authAPI.AgendamentosSalaDesejado.Interface
{
    public interface IAgendamentosSalaDesejadoInterface
    {
        Task<ServiceResponse<List<AgendamentosSalaDesejadoModel>>> ListarAgendamentosDesejadoAtivoAsync();
        Task<ServiceResponse<List<AgendamentosSalaDesejadoModel>>> ListarAgendamentosDesejadoFuncionarioAsync(string email);
        Task<ServiceResponse<string>> CriarAgendamentoDesejadoAsync(AgendamentosSalaDesejadoModel agendamento);
        Task<ServiceResponse<bool>> ApagarAgendamentoDesejadoAsync(int id);
        Task InativarAgendamentoDesejadoAsync();
        Task ChecaSeSalaTemAGendamentoParaSerFeito(string sala);
    }
}
