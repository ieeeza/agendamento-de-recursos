using authAPI.Models;
using authAPI.Sala.DTOs;
using authAPI.Sala.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace authAPI.Sala
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class SalaController(ISalaInterface salaInterface) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<ServiceResponse<List<SalaModel>>>> BuscarTodasAsSalas()
        {
            return Ok(await salaInterface.BuscarTodasAsSalas());
        }

        [HttpGet("disponivel")]
        public async Task<ActionResult<ServiceResponse<List<SalaModel>>>> BuscarSalasDisponiveis(DateOnly data, TimeSpan horarioInicio, TimeSpan horarioFim)
        {
            return Ok(await salaInterface.BuscarSalasDisponiveis(data, horarioInicio, horarioFim));
        }

        [HttpPost("cadastra")]
        public async Task<ActionResult<ServiceResponse<SalaModel>>> CadastrarSalas(SalaModel novaSala)
        {
            return Ok(await salaInterface.CadastrarSalas(novaSala));
        }

        [HttpPost("atualizar/{salaName}")]
        public async Task<ActionResult<ServiceResponse<SalaModel>>> AtualizarSala([FromBody] SalaRequisicaoDto salaRequisicao)
        {
            return Ok(await salaInterface.AtualizarSala(salaRequisicao));
        }

        [HttpPost("deletar/{salaNome}")]
        public async Task<ActionResult<ServiceResponse<SalaModel>>> DeletarSala(string salaNome)
        {
            return Ok(await salaInterface.DeletarSala(salaNome));
        }
    }
}