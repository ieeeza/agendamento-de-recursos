using authAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace authAPI.AgendamentosNotebooks.CriarAgendamentosNotebooks
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class CriarAgendamentosNotebooksController(ICriarAgendamentosNotebooksInterface criarAgendamentosNotebooksService) : ControllerBase
    {
        [HttpPost("agendar")]
        public async Task<ActionResult<ServiceResponse<List<AgendamentosNotebooksModel>>>> CriarAgendamentosNotebooks(List<AgendamentosNotebooksModel> novosAgendamentos)
        {
            return Ok(await criarAgendamentosNotebooksService.CriarAgendamentosNotebooks(novosAgendamentos));
        }
    }
}
