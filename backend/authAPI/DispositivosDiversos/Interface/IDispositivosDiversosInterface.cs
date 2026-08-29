using authAPI.DispositivosDiversos.Dtos.request;
using authAPI.Models;

namespace authAPI.DispositivosDiversos.Interface
{
    public interface IDispositivosDiversosInterface
    {
        Task<ServiceResponse<DispositivosDiversosModel>> GetDispositivoDiversoByIdAsync(int id);
        Task<ServiceResponse<List<DispositivosDiversosModel>>> ListDispositivosDiversosAsync();
        Task<ServiceResponse<List<DispositivosDiversosModel>>> BuscarDispositivosDiversosDisponiveisAsync(DateOnly data, TimeOnly horarioInicio, TimeOnly horarioFim);
        Task<ServiceResponse<DispositivosDiversosModel>> CreateDispositivoDiversoAsync(CreateDispositivoDiversoRequestDto dispositivo);
        Task<ServiceResponse<DispositivosDiversosModel>> UpdateDispositivoDiversoByIdAsync(int id, UpdateDispositivosDiversosRequestDto dispositivo);
        Task<ServiceResponse<bool>> DeleteDispositivoDiversoByIdAsync(int id);
    }
}
