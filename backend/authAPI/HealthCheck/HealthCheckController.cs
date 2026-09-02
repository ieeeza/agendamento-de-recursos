using authAPI.Models;
using Microsoft.AspNetCore.Mvc;
using authAPI.DataContext;

namespace authAPI.HealthCheck
{
    [Route("api/[controller]")]
    [ApiController]
    public class HealthCheckController(ApplicationDbContext dbContext) : ControllerBase
    {
        [HttpGet("health")]
        public async Task<ActionResult<ServiceResponse<int>>> GetHealthStatus()
        {
            bool databaseAvailable = await dbContext.Database.CanConnectAsync();
            ServiceResponse<int> response = new()
            {
                Dados = databaseAvailable ? 200 : 503,
                Mensagem = databaseAvailable ? "API and database are available." : "Database is unavailable.",
                Sucesso = databaseAvailable
            };

            return databaseAvailable ? Ok(response) : StatusCode(StatusCodes.Status503ServiceUnavailable, response);
        }
    }
}
