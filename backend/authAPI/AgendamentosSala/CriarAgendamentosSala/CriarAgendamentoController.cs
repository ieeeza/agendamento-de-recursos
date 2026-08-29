using authAPI.AgendamentosSala.CriarAgendamentosSala.DTOs;
using authAPI.AgendamentosSala.CriarAgendamentosSala.DTOs.response;
using authAPI.Dtos.response;
using authAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace authAPI.AgendamentosSala.CriarAgendamentosSala
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class CriarAgendamentoController(ICriarAgendamentoSalaInterface criarAgendamentoSalaService) : ControllerBase
    {
        [HttpPost("agendar")]
        public async Task<ActionResult<ServiceResponse<ResultadoAgendamentoResposta>>> CriarAgendamentosSala(List<AgendamentosModel> novosAgendamentos)
        {
            return Ok(await criarAgendamentoSalaService.CriarAgendamentosSala(novosAgendamentos));
        }

        [HttpPost("funcao/agendar")]
        public async Task<ActionResult<ServiceResponse<AgendamentosCriarFuncaoResponse>>> CriarAgendamentoSalaFuncao(AgendamentosSalaFuncao agendamentos)
        {
            return Ok(await criarAgendamentoSalaService.CriarAgendamentoSalaFuncao(agendamentos));
        }
    }
}
