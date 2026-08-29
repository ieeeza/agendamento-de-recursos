using authAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace authAPI.HealthCheck
{
    [Route("api/[controller]")]
    [ApiController]
    public class HealthCheckController : ControllerBase
    {
        [HttpGet("health")]
        public ActionResult<ServiceResponse<int>> GetHealthStatus()
        {
            return Ok(new ServiceResponse<int>
            {
                Dados = 200,
                Mensagem = "API is running",
                Sucesso = true
            });
        }
    }
}
