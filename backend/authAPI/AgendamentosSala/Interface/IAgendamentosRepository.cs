namespace authAPI.AgendamentosSala.Interface
{
    public interface IAgendamentosRepository
    {
        Task<List<AgendamentosModel>> BuscarAgendamentosAtivosPorEmailFuncionario(string email);
        Task<List<AgendamentosModel>> BuscarAgendamentosAtivosPorID(int id);
        Task<List<AgendamentosModel>> BuscarAgendamentosAtivosPorSala(string sala, DateOnly data);
        Task<List<AgendamentosModel>> BuscarAgendamentosAtivosDia();
        Task<List<AgendamentosModel>> BuscarAgendamentosDiaSalaEspecifica(string sala);
        Task<List<AgendamentosModel>> BuscarAgendamentosSuporteSom();
        Task<AgendamentosModel?> BuscaAgendamentoAtivoPorID(int id);
        Task<AgendamentosModel?> BuscarAgendamentoAtivoPorIdEmail(int id, string email);
        Task<List<AgendamentosModel>> BuscarAgendamentosAtivosPorNomeSala(string nome);
        Task<List<AgendamentosModel>> BuscarAgendamentosEntreDatas(DateOnly dataInicio, DateOnly dataFim);
        Task<List<AgendamentosModel>> BuscarAgendamentosSalaEspecificaEntreDatas(string sala, DateOnly dataInicio, DateOnly dataFim);
        Task<List<AgendamentosModel>> BuscaAgendamentosConflitante(AgendamentosModel agendamento);
        Task<bool> ChecaSeExisteConflito(AgendamentosModel agendamento);
        Task<bool> ChecaSeExisteConflitoParametros(string sala, DateOnly data, TimeSpan horaInicio, TimeSpan horaFim);
        Task CriarAgendamento(AgendamentosModel agendamento);
        Task InativarAgendamentos(List<AgendamentosModel> agendamentos);
        Task ApagarAgendamento(AgendamentosModel agendamento);
    }
}
