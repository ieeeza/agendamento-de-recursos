using authAPI.AgendamentosSalaDesejado.Interface;
using authAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace authAPI.AgendamentosSalaDesejado
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class AgendamentosSalaDesejadoController(IAgendamentosSalaDesejadoInterface agendamentosSalaDesejadoInterface) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<ServiceResponse<List<AgendamentosSalaDesejadoModel>>>> ListarAgendamentosDesejadoAtivoAsync()
        {
            return Ok(await agendamentosSalaDesejadoInterface.ListarAgendamentosDesejadoAtivoAsync());
        }

        [HttpGet("{email}")]
        public async Task<ActionResult<ServiceResponse<List<AgendamentosSalaDesejadoModel>>>> ListarAgendamentosDesejadoFuncionarioAsync(string email)
        {
            return Ok(await agendamentosSalaDesejadoInterface.ListarAgendamentosDesejadoFuncionarioAsync(email));
        }

        [HttpPost]
        public async Task<ActionResult<ServiceResponse<string>>> CriarAgendamentoDesejadoAsync(AgendamentosSalaDesejadoModel agendamento)
        {
            return Ok(await agendamentosSalaDesejadoInterface.CriarAgendamentoDesejadoAsync(agendamento));
        }

        [HttpPost("apagar")]
        public async Task<ActionResult<ServiceResponse<bool>>> ApagarAgendamentoDesejadoAsync(int id)
        {
            return Ok(await agendamentosSalaDesejadoInterface.ApagarAgendamentoDesejadoAsync(id));
        }
    }
}
