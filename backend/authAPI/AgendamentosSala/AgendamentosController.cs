using authAPI.AgendamentosSala.Interface;
using authAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace authAPI.AgendamentosSala
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class AgendamentosController(IAgendamentosInterface agendamentosInterface) : ControllerBase
    {
        [HttpGet("sala/ativos/{sala}/{date}")]
        public async Task<ActionResult<ServiceResponse<AgendamentosModel>>> BuscarAgendamentosAtivosPorSalaData(string sala, DateOnly date)
        {
            return Ok(await agendamentosInterface.BuscarAgendamentosAtivosPorSalaData(sala, date));
        }

        [HttpGet("funcionario/ativos/{input}")]
        public async Task<ActionResult<ServiceResponse<List<AgendamentosModel>>>> BuscarAgendamentosAtivosPorFuncionario(string input)
        {
            return Ok(await agendamentosInterface.BuscarAgendamentosAtivosPorFuncionario(input));
        }

        [HttpPost("deletar/{email}/{id}")]
        public async Task<ActionResult<ServiceResponse<string>>> ApagarAgendamentoSala(int id, string email)
        {
            return Ok(await agendamentosInterface.ApagarAgendamentoSala(id, email));
        }

        [HttpPost("deletar/{id}")]
        public async Task<ActionResult<ServiceResponse<string>>> ApagarAgendamentoSalaAdministrador(int id, string admin)
        {
            return Ok(await agendamentosInterface.ApagarAgendamentoSalaAdministrador(id, admin));
        }

        [HttpPost("deletar/funcao")]
        public async Task<ActionResult<ServiceResponse<string>>> ApagarListaAgendamentosSala(string email, [FromBody] List<AgendamentosModel> agendamentos)
        {
            return Ok(await agendamentosInterface.ApagarListaAgendamentosSala(email, agendamentos));
        }
    }
}