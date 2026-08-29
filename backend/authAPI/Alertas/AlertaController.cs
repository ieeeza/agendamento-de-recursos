using authAPI.Alertas.Interface;
using authAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace authAPI.Alertas
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class AlertaController(IAlertasInterface alertaInterface) : ControllerBase
    {
        [AllowAnonymous]
        [HttpGet("buscar")]
        public async Task<ActionResult<ServiceResponse<List<AlertasModel>>>> GetAllAlertasAsync()
        {
            return Ok(await alertaInterface.BuscarTodosOsAlertas());
        }

        [HttpPost("criar")]
        public async Task<ActionResult<ServiceResponse<AlertasModel>>> CreateAlertaAsync([FromBody] AlertasModel alerta)
        {
            return Ok(await alertaInterface.CriarAlertas(alerta));
        }

        [HttpPost("deletar/{email}/{id}")]
        public async Task<ActionResult<ServiceResponse<bool>>> DeleteAlertaAsync(int id, string email)
        {
            return Ok(await alertaInterface.DeletarAlertas(id, email));
        }
    }
}