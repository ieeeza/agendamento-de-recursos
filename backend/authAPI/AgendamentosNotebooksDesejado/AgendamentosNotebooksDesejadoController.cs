using authAPI.AgendamentosNotebooksDesejado.Interface;
using authAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace authAPI.AgendamentosNotebooksDesejado
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class AgendamentosNotebooksDesejadoController(IAgendamentosNotebooksDesejadoInterface agendamentosNotebooksDesejadoInterface) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<ServiceResponse<List<AgendamentosNotebooksDesejadoModel>>>> ObterAgendamentosNotebooksDesejadoAsync()
        {
            return Ok(await agendamentosNotebooksDesejadoInterface.ObterAgendamentosNotebooksDesejadoAsync());
        }

        [HttpPost("agendar")]
        public async Task<ActionResult<ServiceResponse<AgendamentosNotebooksDesejadoModel>>> CriarAgendamentoNotebooksDesejadoAsync(List<AgendamentosNotebooksDesejadoModel> novosAgendamentos)
        {
            return Ok(await agendamentosNotebooksDesejadoInterface.CriarAgendamentosNotesbooksDesejadoAsync(novosAgendamentos));
        }

        [HttpPost("deletar")]
        public async Task<ActionResult<ServiceResponse<string>>> DeletarAgendamentoNotebookDesejadoAsync(int id)
        {
            return Ok(await agendamentosNotebooksDesejadoInterface.DeletarAgendamentoNotebookDesejadoAsync(id));
        }
    }
}
