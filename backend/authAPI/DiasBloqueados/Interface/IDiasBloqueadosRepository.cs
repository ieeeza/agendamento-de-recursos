namespace authAPI.DiasBloqueados.Interface
{
    public interface IDiasBloqueadosRepository
    {
        Task<List<DiasBloqueadosModel>> BuscarTodosOsDiasBloqueados();
        Task<bool> VerificarSeDataSobrepoe(DateOnly data);
        Task<DiasBloqueadosModel?> BuscarDiaBloqueadoPorData(DateOnly data);
        Task<DiasBloqueadosModel?> BuscarDiaBloqueadoPorDataESalaAgendamentoSala(DateOnly data, string nomeSala);
        Task<bool> BuscarDiaBloqueadoPorDataAgendamentoSalaNotebook(DateOnly data);
        Task<DiasBloqueadosModel> BuscarDiaBloqueadoPorId(int id);
        Task<List<DateOnly>> BuscarDiasBloqueadosEntreDatas(DateOnly dataInicio, DateOnly dataFim);
        Task CriarDiaBloqueado(DiasBloqueadosModel diaBloqueado);
        Task InativaDiaBloqueado(DiasBloqueadosModel diaBloqueado);
        Task ApagaDiaBloqueado(DiasBloqueadosModel diaBloqueado);
    }
}
