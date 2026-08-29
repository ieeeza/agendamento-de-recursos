using authAPI.Models;

namespace authAPI.AgendamentosDispositivosDiversos.CriarAgendamentosDispositivosDiversos
{
    public interface ICriarAgendamentosDispositivosDiversosInterface
    {
        Task<ServiceResponse<List<AgendamentosDispositivosDiversosModel>>> CriarAgendamentosDispositivosDiversos(List<AgendamentosDispositivosDiversosModel> novosAgendamentos);
    }
}
