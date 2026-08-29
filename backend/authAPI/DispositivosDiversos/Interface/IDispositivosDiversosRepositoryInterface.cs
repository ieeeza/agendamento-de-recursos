namespace authAPI.DispositivosDiversos.Interface
{
    public interface IDispositivosDiversosRepositoryInterface
    {
        Task<List<DispositivosDiversosModel>> GetAllDispositivosDiversosAsync();
        Task<List<DispositivosDiversosModel>> GetDispositivosDiversosDisponiveisAsync(IEnumerable<string> patrimoniosIndisponiveis);
        Task<DispositivosDiversosModel?> GetDispositivoDiversoByIdAsync(int id);
        Task<DispositivosDiversosModel?> GetDispositivoDiversoByPatrimonioAsync(string patrimonio);
        Task<bool> ChecaSeDispositivoDiversoExisteAtivoAsync(string patrimonio);
        Task<bool> ChecaSePatrimonioExisteAsync(string patrimonio, int? ignorarId = null);
        Task CreateDispositivoDiversoAsync(DispositivosDiversosModel dispositivo);
        Task InativarDispositivoDiversoAsync(DispositivosDiversosModel dispositivo);
        Task UpdateDispositivoDiversoAsync(DispositivosDiversosModel dispositivo);
    }
}
