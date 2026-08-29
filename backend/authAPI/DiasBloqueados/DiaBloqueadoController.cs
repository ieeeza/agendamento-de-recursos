using authAPI.DiasBloqueados.Interface;
using authAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace authAPI.DiasBloqueados
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class DiaBloqueadoController(IDiasBloqueadosInterface diasBloqueadosInterface) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<ServiceResponse<List<DiasBloqueadosModel>>>> GetAllDiasBloqueadosAsync()
        {
            return Ok(await diasBloqueadosInterface.BuscarTodosOsDiasBloqueados());
        }

        [HttpPost]
        public async Task<ActionResult<ServiceResponse<DiasBloqueadosModel>>> CreateDiaBloqueadoAsync(DiasBloqueadosModel diaBloqueado)
        {
            return Ok(await diasBloqueadosInterface.CriarDiaBloqueado(diaBloqueado));
        }

        [HttpPost("inativar/{email}/{id}")]
        public async Task<ActionResult<ServiceResponse<DiasBloqueadosModel>>> InativaDiaBloqueadoAsync(int id, string email)
        {
            return Ok(await diasBloqueadosInterface.InativaDiaBloqueado(id, email));
        }

        [HttpPost("deletar/{email}/{id}")]
        public async Task<ActionResult<ServiceResponse<DiasBloqueadosModel>>> ApagarDiaBloqueadoAsync(int id, string email)
        {
            return Ok(await diasBloqueadosInterface.ApagarDiaBloqueado(id, email));
        }
    }
}
