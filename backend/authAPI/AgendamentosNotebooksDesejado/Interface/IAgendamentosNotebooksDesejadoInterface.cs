using authAPI.Models;

namespace authAPI.AgendamentosNotebooksDesejado.Interface
{
    public interface IAgendamentosNotebooksDesejadoInterface
    {
        Task<ServiceResponse<string>> CriarAgendamentosNotesbooksDesejadoAsync(List<AgendamentosNotebooksDesejadoModel> novosAgendamentos);
        Task<ServiceResponse<List<AgendamentosNotebooksDesejadoModel>>> ObterAgendamentosNotebooksDesejadoAsync();
        Task<ServiceResponse<string>> DeletarAgendamentoNotebookDesejadoAsync(int id);
        Task ChecaSeExisteAgendamentoDesejadoParaODia(DateOnly data);
    }
}
