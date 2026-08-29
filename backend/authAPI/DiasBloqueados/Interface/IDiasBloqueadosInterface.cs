using authAPI.Models;

namespace authAPI.DiasBloqueados.Interface
{
    public interface IDiasBloqueadosInterface
    {
        Task<ServiceResponse<List<DiasBloqueadosModel>>> BuscarTodosOsDiasBloqueados();
        Task<ServiceResponse<DiasBloqueadosModel>> CriarDiaBloqueado(DiasBloqueadosModel diaBloqueado);
        Task<ServiceResponse<DiasBloqueadosModel>> InativaDiaBloqueado(int id, string email);
        Task<ServiceResponse<DiasBloqueadosModel>> ApagarDiaBloqueado(int id, string email);
    }
}
