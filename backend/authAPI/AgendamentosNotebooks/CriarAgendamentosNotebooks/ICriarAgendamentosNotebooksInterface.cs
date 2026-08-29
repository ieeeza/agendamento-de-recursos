using authAPI.Models;

namespace authAPI.AgendamentosNotebooks.CriarAgendamentosNotebooks
{
    public interface ICriarAgendamentosNotebooksInterface
    {
        Task<ServiceResponse<List<AgendamentosNotebooksModel>>> CriarAgendamentosNotebooks(List<AgendamentosNotebooksModel> novosAgendamentos);
    }
}
