using authAPI.DispositivosDiversos.Dtos.request;
using authAPI.DispositivosDiversos.Interface;
using authAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace authAPI.DispositivosDiversos
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class DispositivosDiversosController(IDispositivosDiversosInterface dispositivosDiversosInterface) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<ServiceResponse<List<DispositivosDiversosModel>>>> ListDispositivosDiversosAsync()
        {
            return Ok(await dispositivosDiversosInterface.ListDispositivosDiversosAsync());
        }

        [HttpGet("disponivel")]
        public async Task<ActionResult<ServiceResponse<List<DispositivosDiversosModel>>>> BuscarDispositivosDiversosDisponiveisAsync(DateOnly data, TimeOnly horarioInicio, TimeOnly horarioFim)
        {
            return Ok(await dispositivosDiversosInterface.BuscarDispositivosDiversosDisponiveisAsync(data, horarioInicio, horarioFim));
        }

        [HttpPost("create")]
        public async Task<ActionResult<ServiceResponse<DispositivosDiversosModel>>> CreateDispositivoDiversoAsync(CreateDispositivoDiversoRequestDto dispositivo)
        {
            return Ok(await dispositivosDiversosInterface.CreateDispositivoDiversoAsync(dispositivo));
        }

        [HttpPost("delete")]
        public async Task<ActionResult<ServiceResponse<bool>>> DeleteDispositivoDiversoAsync(int id)
        {
            return Ok(await dispositivosDiversosInterface.DeleteDispositivoDiversoByIdAsync(id));
        }

        [HttpPost("update/{id}")]
        public async Task<ActionResult<ServiceResponse<DispositivosDiversosModel>>> UpdateDispositivoDiversoAsync(int id, UpdateDispositivosDiversosRequestDto dispositivo)
        {
            return Ok(await dispositivosDiversosInterface.UpdateDispositivoDiversoByIdAsync(id, dispositivo));
        }
    }
}
