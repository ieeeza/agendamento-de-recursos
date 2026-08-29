namespace authAPI.Alertas.Interface
{
    public interface IAlertasRepository
    {
        Task<List<AlertasModel>> BuscarTodosOsAlertas();
        Task<AlertasModel?> BuscarAlertaPorId(int id);
        Task CriarAlertas(AlertasModel alerta);
        Task DeletarAlertas(AlertasModel alerta);
    }
}
