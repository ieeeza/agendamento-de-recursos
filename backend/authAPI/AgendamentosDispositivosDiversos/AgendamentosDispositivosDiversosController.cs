using authAPI.AgendamentosDispositivosDiversos.Interface;
using authAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace authAPI.AgendamentosDispositivosDiversos
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class AgendamentosDispositivosDiversosController(IAgendamentosDispositivosDiversosInterface agendamentosDispositivosDiversos) : ControllerBase
    {
        [HttpGet("funcionario/ativos/{input}")]
        public async Task<ActionResult<ServiceResponse<List<AgendamentosDispositivosDiversosModel>>>> BuscarAgendamentosDispositivosDiversosAtivosFuncionario(string input)
        {
            return Ok(await agendamentosDispositivosDiversos.BuscarAgendamentosDispositivosDiversosAtivosFuncionario(input));
        }

        [HttpGet("ativos/{data}")]
        public async Task<ActionResult<ServiceResponse<List<AgendamentosDispositivosDiversosModel>>>> BuscarAgendamentosDispositivosDiversosAtivosData(DateOnly data)
        {
            return Ok(await agendamentosDispositivosDiversos.BuscarAgendamentosDispositivosDiversosAtivosData(data));
        }

        [HttpPost("deletar/{email}/{id}")]
        public async Task<ActionResult<ServiceResponse<string>>> ApagarAgendamentoDispositivoDiverso(int id, string email)
        {
            return Ok(await agendamentosDispositivosDiversos.ApagarAgendamentoDispositivoDiverso(id, email));
        }

        [HttpPost("deletar/{id}")]
        public async Task<ActionResult<ServiceResponse<string>>> ApagarAgendamentoDispositivoDiversoAdministrador(int id, string admin)
        {
            return Ok(await agendamentosDispositivosDiversos.ApagarAgendamentoDispositivoDiversoAdministrador(id, admin));
        }
    }
}
