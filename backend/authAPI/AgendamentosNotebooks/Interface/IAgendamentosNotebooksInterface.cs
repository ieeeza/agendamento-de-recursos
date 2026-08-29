using authAPI.Dtos;
using authAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace authAPI.AgendamentosNotebooks.Interface
{
    public interface IAgendamentosNotebooksInterface
    {
        Task<ServiceResponse<List<AgendamentosNotebooksModel>>> BuscarAgendamentosNotebooksAtivosFuncionario(string input);
        Task<ServiceResponse<List<AgendamentosNotebooksModel>>> BuscarAgendamentosNotebookAtivosData(DateOnly data);
        Task<ServiceResponse<List<AgendamentosNotebooksModel>>> BuscarAgendamentosNotebooksAtivosDataTempo([FromBody] NotebooksAgendamentosDados NotebooksAgendamentosDados);
        Task<ServiceResponse<string>> ApagarAgendamentoNotebook(int id, string email);
        Task<ServiceResponse<string>> ApagarAgendamentoNotebookAdministrador(int id, string email);
        Task ApagarAgendamentosNotebooksEntreDatas(DateOnly dataInicio, DateOnly dataFim);
    }
}