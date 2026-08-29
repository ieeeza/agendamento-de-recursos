using authAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace authAPI.AgendamentosDispositivosDiversos.CriarAgendamentosDispositivosDiversos
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class CriarAgendamentosDispositivosDiversosController(ICriarAgendamentosDispositivosDiversosInterface criarAgendamentosDispositivosDiversosService) : ControllerBase
    {
        [HttpPost("agendar")]
        public async Task<ActionResult<ServiceResponse<List<AgendamentosDispositivosDiversosModel>>>> CriarAgendamentosDispositivosDiversos(List<AgendamentosDispositivosDiversosModel> novosAgendamentos)
        {
            return Ok(await criarAgendamentosDispositivosDiversosService.CriarAgendamentosDispositivosDiversos(novosAgendamentos));
        }
    }
}
