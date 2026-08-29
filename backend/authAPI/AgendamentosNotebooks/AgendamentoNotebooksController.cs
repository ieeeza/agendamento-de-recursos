using authAPI.AgendamentosNotebooks.Interface;
using authAPI.Dtos;
using authAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace authAPI.AgendamentosNotebooks
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class AgendamentoNotebooksController(IAgendamentosNotebooksInterface notebooksAgendamentos) : ControllerBase
    {
        [HttpGet("funcionario/ativos/{input}")]
        public async Task<ActionResult<ServiceResponse<List<AgendamentosNotebooksModel>>>> BuscarAgendamentosNotebooksAtivosFuncionario(string input)
        {
            return Ok(await notebooksAgendamentos.BuscarAgendamentosNotebooksAtivosFuncionario(input));
        }

        [HttpGet("ativos/{data}")]
        public async Task<ActionResult<ServiceResponse<List<AgendamentosNotebooksModel>>>> BuscarAgendamentosNotebookAtivosData(DateOnly data)
        {
            return Ok(await notebooksAgendamentos.BuscarAgendamentosNotebookAtivosData(data));
        }

        [HttpPost("disponiveis")]
        public async Task<ActionResult<ServiceResponse<List<AgendamentosNotebooksModel>>>> BuscarAgendamentosNotebooksAtivosDataTempo([FromBody] NotebooksAgendamentosDados NotebooksAgendamentosDados)
        {
            return Ok(await notebooksAgendamentos.BuscarAgendamentosNotebooksAtivosDataTempo(NotebooksAgendamentosDados));
        }

        [HttpPost("deletar/{email}/{id}")]
        public async Task<ActionResult<ServiceResponse<AgendamentosNotebooksModel>>> ApagarAgendamentoNotebook(int id, string email)
        {
            return Ok(await notebooksAgendamentos.ApagarAgendamentoNotebook(id, email));
        }

        [HttpPost("deletar/{id}")]
        public async Task<ActionResult<ServiceResponse<AgendamentosNotebooksModel>>> ApagarAgendamentoNotebookAdministrador(int id, string admin)
        {
            return Ok(await notebooksAgendamentos.ApagarAgendamentoNotebookAdministrador(id, admin));
        }
    }
}