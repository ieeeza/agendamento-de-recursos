using authAPI.Models;

namespace authAPI.Notebooks.Interface
{
    public interface INotebooksInterface
    {
        Task<ServiceResponse<List<NotebooksModel>>> BuscarTodosOsNotebooks();
        Task<ServiceResponse<NotebooksModel>> BuscarNotebooksPorPatrimonio(string patrimonio);
        Task<ServiceResponse<List<NotebooksModel>>> BuscarDisponabilidadeDeAgendamentoDia(DateOnly data, TimeSpan horarioInicio, TimeSpan horarioFim);
        Task<ServiceResponse<List<NotebooksModel>>> BuscarDisponabilidadeDeAgendamentoVariosDias(DateOnly data, DateOnly dataEntrega);
        Task<ServiceResponse<NotebooksModel>> CadastrarNotebook(NotebooksModel novoNotebook);
        Task<ServiceResponse<NotebooksModel>> AlterarNotebook(string patrimonio, NotebooksModel alteradoNotebook);
        Task<ServiceResponse<NotebooksModel>> DeletarNotebook(string patrimonio);
        Task<ServiceResponse<NotebooksModel>> MudarDisponibilidadeNotebook(bool disponivel, string patrimonio);
    }
}