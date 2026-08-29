using authAPI.AgendamentosNotebooksDesejado.Interface;
using authAPI.DataContext;
using Microsoft.EntityFrameworkCore;

namespace authAPI.AgendamentosNotebooksDesejado
{
    public class AgendamentosNotebooksDesejadoRepository(ApplicationDbContext context) : IAgendamentosNotebooksDesejadoRepositoryInterface
    {
        public async Task<AgendamentosNotebooksDesejadoModel?> BuscaAgendamentoDesejadoPorId(int id)
        {
            return await context.AgendamentosNotebooksDesejados.FirstOrDefaultAsync(a => a.Id == id && a.Ativo);
        }

        public async Task<List<AgendamentosNotebooksDesejadoModel>> ChecaSeExisteAgendamentoDesejadoParaODia(DateOnly data)
        {
            return await context.AgendamentosNotebooksDesejados
                .Where(a => a.Data == data && a.Ativo)
                .OrderBy(a => a.CriadoEm)
                .ThenBy(a => a.Id)
                .ToListAsync();
        }

        public async Task CriarAgendamentosNotesbooksDesejadoAsync(AgendamentosNotebooksDesejadoModel novoAgendamento)
        {
            context.AgendamentosNotebooksDesejados.Add(novoAgendamento);
            await context.SaveChangesAsync();
        }
        public async Task DeletarAgendamentoNotebookDesejadoAsync(AgendamentosNotebooksDesejadoModel agendamento)
        {
            context.AgendamentosNotebooksDesejados.Remove(agendamento);
            await context.SaveChangesAsync();
        }
        public async Task<List<AgendamentosNotebooksDesejadoModel>> ObterAgendamentosNotebooksDesejadoAsync()
        {
            return await context.AgendamentosNotebooksDesejados.Where(x => x.Ativo).ToListAsync();
        }
        public async Task<bool> VerificaSeJaExisteAgendamentoDesejadoParaFuncionarioDia(AgendamentosNotebooksDesejadoModel agendamento)
        {
            return await context.AgendamentosNotebooksDesejados.AnyAsync(a =>
                a.FuncionarioName == agendamento.FuncionarioName &&
                a.NotebookPatrimonio == agendamento.NotebookPatrimonio &&
                a.Data == agendamento.Data &&
                a.HorarioInicio == agendamento.HorarioInicio &&
                a.HorarioTermino == agendamento.HorarioTermino &&
                a.Ativo);
        }
    }
}
