using authAPI.Models;


namespace authAPI.AgendamentosSala.Interface
{
    public interface IAgendamentosInterface
    {
        Task<ServiceResponse<List<AgendamentosModel>>> BuscarAgendamentosAtivosPorSalaData(string sala, DateOnly data);
        Task<ServiceResponse<List<AgendamentosModel>>> BuscarAgendamentosAtivosPorFuncionario(string input);
        Task<ServiceResponse<string>> ApagarAgendamentoSala(int id, string email);
        Task ApagarAgendamentosSalaEntreDatas(DateOnly dataInicio, DateOnly dataFim);
        Task ApagarAgendamentosSalaEspecificaEntreDatas(string sala, DateOnly dataInicio, DateOnly dataFim);
        Task<ServiceResponse<string>> ApagarAgendamentoSalaAdministrador(int id, string admin);
        Task<ServiceResponse<string>> ApagarListaAgendamentosSala(string emailFuncionario, List<AgendamentosModel> agendamentos);
    }
}