namespace authAPI.AgendamentosNotebooksDesejado.Interface
{
    public interface IAgendamentosNotebooksDesejadoRepositoryInterface
    {
        Task<List<AgendamentosNotebooksDesejadoModel>> ObterAgendamentosNotebooksDesejadoAsync();
        Task CriarAgendamentosNotesbooksDesejadoAsync(AgendamentosNotebooksDesejadoModel novoAgendamento);
        Task DeletarAgendamentoNotebookDesejadoAsync(AgendamentosNotebooksDesejadoModel agendamento);
        Task<bool> VerificaSeJaExisteAgendamentoDesejadoParaFuncionarioDia(AgendamentosNotebooksDesejadoModel agendamento);
        Task<List<AgendamentosNotebooksDesejadoModel>> ChecaSeExisteAgendamentoDesejadoParaODia(DateOnly data);
        Task<AgendamentosNotebooksDesejadoModel?> BuscaAgendamentoDesejadoPorId(int id);
    }
}
