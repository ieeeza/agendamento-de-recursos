namespace authAPI.AgendamentosDispositivosDiversos.Interface
{
    public interface IAgendamentosDispositivosDiversosRepository
    {
        Task<AgendamentosDispositivosDiversosModel?> BuscarAgendamentoDispositivoDiversoPorId(int id);
        Task<List<AgendamentosDispositivosDiversosModel>> BuscarAgendamentosDispositivosDiversosPorId(int id);
        Task<List<AgendamentosDispositivosDiversosModel>> BuscarAgendamentosDispositivosDiversosPorEmailFuncionario(string email);
        Task<List<AgendamentosDispositivosDiversosModel>> BuscarAgendamentosDispositivosDiversosDoDia();
        Task<List<AgendamentosDispositivosDiversosModel>> BuscarAgendamentosDispositivosDiversosParaInativar();
        Task<List<AgendamentosDispositivosDiversosModel>> BuscarAgendamentosDispositivosDiversosPorData(DateOnly data);
        Task<List<AgendamentosDispositivosDiversosModel>> BuscarAgendamentosDispositivosDiversosPorPatrimonio(string patrimonio);
        Task<List<string>> BuscarPatrimoniosIndisponiveis(DateOnly data, TimeOnly horarioInicio, TimeOnly horarioFim);
        Task<AgendamentosDispositivosDiversosModel?> BuscarAgendamentoDispositivoDiversoPorIdEmail(int id, string email);
        Task<List<AgendamentosDispositivosDiversosModel>> BuscarAgendamentosEntreDatas(DateOnly dataInicio, DateOnly dataFim);
        Task CriarAgendamentos(List<AgendamentosDispositivosDiversosModel> agendamentos);
        Task InativarAgendamentos(List<AgendamentosDispositivosDiversosModel> agendamentos);
        Task ApagarAgendamento(AgendamentosDispositivosDiversosModel agendamento);
        Task<bool> AgendamentoExiste(AgendamentosDispositivosDiversosModel agendamento);
    }
}
