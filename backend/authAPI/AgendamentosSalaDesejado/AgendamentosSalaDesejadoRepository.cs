using authAPI.AgendamentosSalaDesejado.Interface;
using authAPI.DataContext;
using Microsoft.EntityFrameworkCore;
using static authAPI.AgendamentosSalaDesejado.EnumsSala;

namespace authAPI.AgendamentosSalaDesejado
{
    public class AgendamentosSalaDesejadoRepository(ApplicationDbContext context) : IAgendamentosSalaDesejadoRepositoryInterface
    {
        public async Task<List<AgendamentosSalaDesejadoModel>> BuscarAgendamentosPorFuncionarioEmail(string email)
        {
            return await context.AgendamentosSalaDesejados.Where(a => a.FuncionarioName == email && a.Ativo).ToListAsync();
        }

        public async Task<AgendamentosSalaDesejadoModel?> BuscarAgendamentoPorId(int id)
        {
            return await context.AgendamentosSalaDesejados.FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<List<AgendamentosSalaDesejadoModel>> BuscarAgendamentosPassados()
        {
            return await context.AgendamentosSalaDesejados.Where(a => a.Ativo && a.Data < DateOnly.FromDateTime(DateTime.UtcNow)).ToListAsync();
        }

        public async Task<List<AgendamentosSalaDesejadoModel>> ListarAgendamentosDesejadoAtivoAsync()
        {
            return await context.AgendamentosSalaDesejados.Where(a => a.Ativo).ToListAsync();
        }

        public async Task<bool> VerificarSeJaExisteAgendamentosDesejadoParaFuncionario(AgendamentosSalaDesejadoModel agendamento)
        {
            return await context.AgendamentosSalaDesejados.AnyAsync(x =>
                x.Ativo &&
                x.Status == StatusDesseAgendamentoSala.Aguardando &&
                x.FuncionarioName == agendamento.FuncionarioName &&
                x.Sala == agendamento.Sala &&
                x.Data == agendamento.Data &&
                x.Inicio == agendamento.Inicio &&
                x.Fim == agendamento.Fim
            );
        }

        public async Task CriaAgendamentosSalaDesejadoAsync(AgendamentosSalaDesejadoModel agendamento)
        {
            context.AgendamentosSalaDesejados.Add(agendamento);
            await context.SaveChangesAsync();
        }

        public async Task ApagarAgendamentoDesejadoAsync(AgendamentosSalaDesejadoModel agendamento)
        {
            context.AgendamentosSalaDesejados.Remove(agendamento);
            await context.SaveChangesAsync();
        }

        public async Task InativarVariosAgendamentoDesejadoAsync(List<AgendamentosSalaDesejadoModel> agendamentos)
        {
            foreach (AgendamentosSalaDesejadoModel agendamento in agendamentos)
            {
                agendamento.Status = StatusDesseAgendamentoSala.Expirado;
                agendamento.Ativo = false;
                context.AgendamentosSalaDesejados.Update(agendamento);
            }

            await context.SaveChangesAsync();
        }

        public async Task<List<AgendamentosSalaDesejadoModel>> BuscarAgendamentosDesejadosAtivosParaSala(string sala)
        {
            return await context.AgendamentosSalaDesejados
                .Where(a => a.Ativo && a.Sala == sala)
                .OrderBy(x => x.CriadoEm)
                .ThenBy(x => x.Id)
                .ToListAsync();
        }
    }
}
