using authAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace authAPI.Alertas.Interface
{
    public interface IAlertasInterface
    {
        Task<ServiceResponse<List<AlertasModel>>> BuscarTodosOsAlertas();
        Task<ServiceResponse<AlertasModel>> CriarAlertas([FromBody] AlertasModel alerta);
        Task<ServiceResponse<bool>> DeletarAlertas(int id, string email);
    }
}