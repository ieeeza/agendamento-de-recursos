using authAPI.Models;

namespace authAPI.AgendamentosDispositivosDiversos.Interface
{
    public interface IAgendamentosDispositivosDiversosInterface
    {
        Task<ServiceResponse<List<AgendamentosDispositivosDiversosModel>>> BuscarAgendamentosDispositivosDiversosAtivosFuncionario(string input);
        Task<ServiceResponse<List<AgendamentosDispositivosDiversosModel>>> BuscarAgendamentosDispositivosDiversosAtivosData(DateOnly data);
        Task<ServiceResponse<string>> ApagarAgendamentoDispositivoDiverso(int id, string email);
        Task<ServiceResponse<string>> ApagarAgendamentoDispositivoDiversoAdministrador(int id, string email);
        Task ApagarAgendamentosDispositivosDiversosEntreDatas(DateOnly dataInicio, DateOnly dataFim);
    }
}
