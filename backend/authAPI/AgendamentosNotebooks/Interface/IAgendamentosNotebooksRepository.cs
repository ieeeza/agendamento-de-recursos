namespace authAPI.AgendamentosNotebooks.Interface
{
    public interface IAgendamentosNotebooksRepository
    {
        Task<AgendamentosNotebooksModel?> BuscarAgendamentoNotebooksPorId(int id);
        Task<List<AgendamentosNotebooksModel>> BuscarAgendamentosNotebooksPorId(int id);
        Task<List<AgendamentosNotebooksModel>> BuscarNotebooksAgendamentsPorEmailFuncionario(string email);
        Task<List<AgendamentosNotebooksModel>> BuscarAgendamentosNotebookDoDia();
        Task<List<AgendamentosNotebooksModel>> BuscarAgendamentosNotebookParaInativarEntrega();
        Task<List<AgendamentosNotebooksModel>> BuscarAgendamentosNotebookParaInativarDia();
        Task<List<AgendamentosNotebooksModel>> BuscarAgendamentoNotebooksPorData(DateOnly data);
        Task<List<AgendamentosNotebooksModel>> BuscarAgendamentoNotebooksPorPatrimonio(string patrimonio);
        Task<List<string>> BuscarAgendamentosSobrepondoVariosDias(DateOnly data, DateOnly dataEntrega);
        Task<List<string>> BuscarAgendamentosSobrepondoDiaUnico(DateOnly data, TimeSpan inicioComBuffer, TimeSpan fimComBuffer, TimeSpan horarioInicio, TimeSpan horarioFim);
        Task<AgendamentosNotebooksModel?> BuscarAgendamentoNotebooksPorIdEmail(int id, string email);
        Task<List<AgendamentosNotebooksModel>> BuscarAgendamentosEntreDatas(DateOnly dataInicio, DateOnly dataFim);
        Task CriarAgendamentos(List<AgendamentosNotebooksModel> agendamentos);
        Task InativarAgendamento(List<AgendamentosNotebooksModel> agendamentos);
        Task ApagarAgendamento(AgendamentosNotebooksModel agendamento);
        Task<bool> AgendamentoExiste(AgendamentosNotebooksModel agendamento);
    }
}
