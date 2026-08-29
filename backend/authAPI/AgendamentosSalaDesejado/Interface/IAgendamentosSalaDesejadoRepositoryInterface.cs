namespace authAPI.AgendamentosSalaDesejado.Interface
{
    public interface IAgendamentosSalaDesejadoRepositoryInterface
    {
        Task<List<AgendamentosSalaDesejadoModel>> ListarAgendamentosDesejadoAtivoAsync();
        Task<List<AgendamentosSalaDesejadoModel>> BuscarAgendamentosPorFuncionarioEmail(string email);
        Task<AgendamentosSalaDesejadoModel?> BuscarAgendamentoPorId(int id);
        Task<List<AgendamentosSalaDesejadoModel>> BuscarAgendamentosPassados();
        Task<List<AgendamentosSalaDesejadoModel>> BuscarAgendamentosDesejadosAtivosParaSala(string sala);
        Task<bool> VerificarSeJaExisteAgendamentosDesejadoParaFuncionario(AgendamentosSalaDesejadoModel agendamento);
        Task CriaAgendamentosSalaDesejadoAsync(AgendamentosSalaDesejadoModel agendamento);
        Task InativarVariosAgendamentoDesejadoAsync(List<AgendamentosSalaDesejadoModel> agendamentos);
        Task ApagarAgendamentoDesejadoAsync(AgendamentosSalaDesejadoModel agendamento);
    }
}
