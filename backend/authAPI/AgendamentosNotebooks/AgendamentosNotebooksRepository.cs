using authAPI.AgendamentosNotebooks.Interface;
using authAPI.DataContext;
using Microsoft.EntityFrameworkCore;

namespace authAPI.AgendamentosNotebooks
{
    public class AgendamentosNotebooksRepository(ApplicationDbContext context) : IAgendamentosNotebooksRepository
    {

        public async Task<AgendamentosNotebooksModel?> BuscarAgendamentoNotebooksPorId(int id)
        {
            return await context.NotebooksAgendamentos.FirstOrDefaultAsync(x => x.Id == id);
        }
        public async Task<List<AgendamentosNotebooksModel>> BuscarAgendamentosNotebooksPorId(int id)
        {
            return await context.NotebooksAgendamentos.Where(x => x.Id == id).ToListAsync();
        }
        public async Task<List<AgendamentosNotebooksModel>> BuscarNotebooksAgendamentsPorEmailFuncionario(string email)
        {
            return await context.NotebooksAgendamentos.Where(x => x.FuncionarioName == email && x.Ativo).ToListAsync();
        }
        public async Task<List<AgendamentosNotebooksModel>> BuscarAgendamentosNotebookDoDia()
        {
            DateOnly hoje = DateOnly.FromDateTime(DateTime.Now);
            return await context.NotebooksAgendamentos
                .Where(a => a.Data == hoje && a.Ativo)
                .ToListAsync();
        }
        public async Task<List<AgendamentosNotebooksModel>> BuscarAgendamentosNotebookParaInativarEntrega()
        {
            DateOnly hoje = DateOnly.FromDateTime(DateTime.Now);
            return await context.NotebooksAgendamentos
                .Where(a => a.DataEntrega < hoje && a.DataEntrega != null && a.Ativo)
                .ToListAsync();
        }
        public async Task<List<AgendamentosNotebooksModel>> BuscarAgendamentosNotebookParaInativarDia()
        {
            DateOnly hoje = DateOnly.FromDateTime(DateTime.Now);
            return await context.NotebooksAgendamentos
                .Where(a => a.Data < hoje && a.DataEntrega == null && a.Ativo)
                .ToListAsync();
        }
        public async Task<List<AgendamentosNotebooksModel>> BuscarAgendamentoNotebooksPorData(DateOnly data)
        {
            return await context.NotebooksAgendamentos.Where(x => x.Data == data && x.Ativo).ToListAsync();
        }
        public async Task<List<AgendamentosNotebooksModel>> BuscarAgendamentoNotebooksPorPatrimonio(string patrimonio)
        {
            return await context.NotebooksAgendamentos.Where(x => x.NotebookPatrimonio == patrimonio && x.Ativo).ToListAsync();
        }
        public async Task<List<string>> BuscarAgendamentosSobrepondoVariosDias(DateOnly data, DateOnly dataEntrega)
        {
            return await context.NotebooksAgendamentos.Where(x => x.Ativo && x.Data <= dataEntrega && (x.DataEntrega ?? x.Data) >= data)
                .Select(x => x.NotebookPatrimonio).ToListAsync();
        }
        public async Task<List<string>> BuscarAgendamentosSobrepondoDiaUnico(DateOnly data, TimeSpan inicioComBuffer, TimeSpan fimComBuffer, TimeSpan horarioInicio, TimeSpan horarioFim)
        {
            return await context.NotebooksAgendamentos
                .Where(x =>
                    x.Ativo &&
                    (
                        // Agendamentos de dia único
                        (x.DataEntrega == null && x.Data == data &&
                            ((horarioInicio >= x.HorarioInicio && horarioInicio < x.HorarioTermino) ||
                            (horarioFim > x.HorarioInicio && horarioFim <= x.HorarioTermino) ||
                            (horarioInicio <= x.HorarioInicio && horarioFim >= x.HorarioTermino) ||
                            (horarioInicio < x.HorarioTermino && fimComBuffer > x.HorarioInicio) ||
                            (inicioComBuffer < x.HorarioTermino && horarioFim > x.HorarioInicio))
                        )
                        ||
                        // Agendamentos de vários dias que abrangem esta data
                        (x.DataEntrega != null && x.Data <= data && x.DataEntrega >= data)
                    )
                )
                .Select(x => x.NotebookPatrimonio).ToListAsync();
        }
        public async Task<AgendamentosNotebooksModel?> BuscarAgendamentoNotebooksPorIdEmail(int id, string email)
        {
            return await context.NotebooksAgendamentos.FirstOrDefaultAsync(x => x.Id == id && x.FuncionarioName == email && x.Ativo);
        }
        public async Task<List<AgendamentosNotebooksModel>> BuscarAgendamentosEntreDatas(DateOnly dataInicio, DateOnly dataFim)
        {
            return await context.NotebooksAgendamentos.Where(x => x.Data >= dataInicio && x.Data <= dataFim && x.Ativo).ToListAsync();
        }
        public async Task CriarAgendamentos(List<AgendamentosNotebooksModel> agendamentos)
        {
            await context.NotebooksAgendamentos.AddRangeAsync(agendamentos);
            await context.SaveChangesAsync();
        }
        public async Task InativarAgendamento(List<AgendamentosNotebooksModel> agendamentos)
        {
            foreach (AgendamentosNotebooksModel agendamento in agendamentos)
            {
                agendamento.Ativo = false;
            }
            context.NotebooksAgendamentos.UpdateRange(agendamentos);
            await context.SaveChangesAsync();
        }
        public async Task ApagarAgendamento(AgendamentosNotebooksModel agendamento)
        {
            context.Remove(agendamento);
            await context.SaveChangesAsync();
        }
        public async Task<bool> AgendamentoExiste(AgendamentosNotebooksModel agendamento)
        {
            DateOnly dataInicio = agendamento.Data;
            DateOnly dataFim = agendamento.DataEntrega ?? dataInicio;

            return await context.NotebooksAgendamentos.AnyAsync(x =>
                x.NotebookPatrimonio == agendamento.NotebookPatrimonio && x.Ativo &&
                (
                    dataInicio <= (x.DataEntrega ?? x.Data) &&
                    dataFim >= x.Data
                    && (
                        agendamento.DiaTodo ||
                        agendamento.DataEntrega != null ||
                        x.DiaTodo ||
                        x.DataEntrega != null ||
                        (agendamento.HorarioInicio < x.HorarioTermino && agendamento.HorarioTermino > x.HorarioInicio)
                    )
                )
            );
        }
    }
}
