using authAPI.AgendamentosDispositivosDiversos.Interface;
using authAPI.DataContext;
using Microsoft.EntityFrameworkCore;

namespace authAPI.AgendamentosDispositivosDiversos
{
    public class AgendamentosDispositivosDiversosRepository(ApplicationDbContext context) : IAgendamentosDispositivosDiversosRepository
    {
        public async Task<AgendamentosDispositivosDiversosModel?> BuscarAgendamentoDispositivoDiversoPorId(int id)
        {
            return await context.AgendamentosDispositivosDiversos.FirstOrDefaultAsync(x => x.Id == id && x.Ativo);
        }

        public async Task<List<AgendamentosDispositivosDiversosModel>> BuscarAgendamentosDispositivosDiversosPorId(int id)
        {
            return await context.AgendamentosDispositivosDiversos.Where(x => x.Id == id && x.Ativo).ToListAsync();
        }

        public async Task<List<AgendamentosDispositivosDiversosModel>> BuscarAgendamentosDispositivosDiversosPorEmailFuncionario(string email)
        {
            return await context.AgendamentosDispositivosDiversos.Where(x => x.EmailFuncionario == email && x.Ativo).ToListAsync();
        }

        public async Task<List<AgendamentosDispositivosDiversosModel>> BuscarAgendamentosDispositivosDiversosDoDia()
        {
            DateOnly hoje = DateOnly.FromDateTime(DateTime.Now);
            return await context.AgendamentosDispositivosDiversos
                .Where(a => a.Data == hoje && a.Ativo)
                .ToListAsync();
        }

        public async Task<List<AgendamentosDispositivosDiversosModel>> BuscarAgendamentosDispositivosDiversosParaInativar()
        {
            DateOnly hoje = DateOnly.FromDateTime(DateTime.Now);
            return await context.AgendamentosDispositivosDiversos
                .Where(a => a.Data < hoje && a.Ativo)
                .ToListAsync();
        }

        public async Task<List<AgendamentosDispositivosDiversosModel>> BuscarAgendamentosDispositivosDiversosPorData(DateOnly data)
        {
            return await context.AgendamentosDispositivosDiversos.Where(x => x.Data == data && x.Ativo).ToListAsync();
        }

        public async Task<List<AgendamentosDispositivosDiversosModel>> BuscarAgendamentosDispositivosDiversosPorPatrimonio(string patrimonio)
        {
            return await context.AgendamentosDispositivosDiversos.Where(x => x.Patrimonio == patrimonio && x.Ativo).ToListAsync();
        }

        public async Task<List<string>> BuscarPatrimoniosIndisponiveis(DateOnly data, TimeOnly horarioInicio, TimeOnly horarioFim)
        {
            return await context.AgendamentosDispositivosDiversos
                .Where(x =>
                    x.Ativo &&
                    x.Data == data &&
                    horarioInicio < x.HorarioFim &&
                    horarioFim > x.HorarioInicio
                )
                .Select(x => x.Patrimonio)
                .ToListAsync();
        }

        public async Task<AgendamentosDispositivosDiversosModel?> BuscarAgendamentoDispositivoDiversoPorIdEmail(int id, string email)
        {
            return await context.AgendamentosDispositivosDiversos.FirstOrDefaultAsync(x => x.Id == id && x.EmailFuncionario == email && x.Ativo);
        }

        public async Task<List<AgendamentosDispositivosDiversosModel>> BuscarAgendamentosEntreDatas(DateOnly dataInicio, DateOnly dataFim)
        {
            return await context.AgendamentosDispositivosDiversos.Where(x => x.Data >= dataInicio && x.Data <= dataFim && x.Ativo).ToListAsync();
        }

        public async Task CriarAgendamentos(List<AgendamentosDispositivosDiversosModel> agendamentos)
        {
            await context.AgendamentosDispositivosDiversos.AddRangeAsync(agendamentos);
            await context.SaveChangesAsync();
        }

        public async Task InativarAgendamentos(List<AgendamentosDispositivosDiversosModel> agendamentos)
        {
            foreach (AgendamentosDispositivosDiversosModel agendamento in agendamentos)
            {
                agendamento.Ativo = false;
            }

            context.AgendamentosDispositivosDiversos.UpdateRange(agendamentos);
            await context.SaveChangesAsync();
        }

        public async Task ApagarAgendamento(AgendamentosDispositivosDiversosModel agendamento)
        {
            context.AgendamentosDispositivosDiversos.Remove(agendamento);
            await context.SaveChangesAsync();
        }

        public async Task<bool> AgendamentoExiste(AgendamentosDispositivosDiversosModel agendamento)
        {
            return await context.AgendamentosDispositivosDiversos.AnyAsync(x =>
                x.Patrimonio == agendamento.Patrimonio &&
                x.Data == agendamento.Data &&
                x.Ativo &&
                agendamento.HorarioInicio < x.HorarioFim &&
                agendamento.HorarioFim > x.HorarioInicio
            );
        }
    }
}
