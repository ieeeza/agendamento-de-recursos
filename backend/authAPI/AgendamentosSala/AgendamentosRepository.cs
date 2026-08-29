using authAPI.AgendamentosSala.Interface;
using authAPI.DataContext;
using Microsoft.EntityFrameworkCore;

namespace authAPI.AgendamentosSala
{
    public class AgendamentosRepository(ApplicationDbContext context) : IAgendamentosRepository
    {
        public async Task<List<AgendamentosModel>> BuscarAgendamentosAtivosPorEmailFuncionario(string email)
        {
            return await context.Agendamentos.Where(x => x.FuncionarioName == email && x.Ativo).ToListAsync();
        }
        public async Task<List<AgendamentosModel>> BuscarAgendamentosAtivosPorID(int id)
        {
            return await context.Agendamentos.Where(x => x.Id == id && x.Ativo).ToListAsync();
        }
        public async Task<List<AgendamentosModel>> BuscarAgendamentosAtivosDia()
        {
            DateOnly hoje = DateOnly.FromDateTime(DateTime.Now);
            return await context.Agendamentos
                .Where(a => a.Data < hoje && a.Ativo)
                .ToListAsync();
        }
        public async Task<List<AgendamentosModel>> BuscarAgendamentosDiaSalaEspecifica(string sala)
        {
            DateOnly hoje = DateOnly.FromDateTime(DateTime.Now);
            return await context.Agendamentos
                .Where(a => a.Data == hoje && a.Ativo && a.SalaName == sala)
                .ToListAsync();
        }
        public async Task<List<AgendamentosModel>> BuscarAgendamentosSuporteSom()
        {
            DateOnly hoje = DateOnly.FromDateTime(DateTime.Now);
            return await context.Agendamentos
                .Where(a => a.Data == hoje && a.Ativo && a.Som)
                .ToListAsync();
        }
        public async Task<AgendamentosModel?> BuscaAgendamentoAtivoPorID(int id)
        {
            return await context.Agendamentos.FirstOrDefaultAsync(x => x.Id == id && x.Ativo);
        }
        public async Task<List<AgendamentosModel>> BuscarAgendamentosAtivosPorSala(string sala, DateOnly data)
        {
            return await context.Agendamentos.Where(x => x.SalaName == sala && x.Ativo && x.Data == data).ToListAsync();
        }
        public async Task<AgendamentosModel?> BuscarAgendamentoAtivoPorIdEmail(int id, string email)
        {
            return await context.Agendamentos.FirstOrDefaultAsync(x => x.Id == id && x.FuncionarioName == email && x.Ativo);
        }
        public async Task<List<AgendamentosModel>> BuscarAgendamentosAtivosPorNomeSala(string nome)
        {
            return await context.Agendamentos.Where(x => x.SalaName == nome && x.Ativo).ToListAsync();
        }
        public async Task<List<AgendamentosModel>> BuscarAgendamentosEntreDatas(DateOnly dataInicio, DateOnly dataFim)
        {
            return await context.Agendamentos.Where(x => x.Data >= dataInicio && x.Data <= dataFim && x.Ativo).ToListAsync();
        }
        public async Task<List<AgendamentosModel>> BuscarAgendamentosSalaEspecificaEntreDatas(string sala, DateOnly dataInicio, DateOnly dataFim)
        {
            return await context.Agendamentos.Where(x => x.SalaName == sala && x.Data >= dataInicio && x.Data <= dataFim && x.Ativo).ToListAsync();
        }
        public async Task<bool> ChecaSeExisteConflito(AgendamentosModel agendamento)
        {
            return await context.Agendamentos.AnyAsync(x => x.SalaName == agendamento.SalaName
                && x.Data == agendamento.Data
                && x.Ativo &&
                (
                    agendamento.HorarioInicio < x.HorarioTermino &&
                    agendamento.HorarioTermino > x.HorarioInicio
                ));
        }

        public async Task<bool> ChecaSeExisteConflitoParametros(string sala, DateOnly data, TimeSpan horaInicio, TimeSpan horaFim)
        {
            return await context.Agendamentos.AnyAsync(x => x.SalaName == sala
                && x.Data == data
                && x.Ativo &&
                (
                    horaInicio < x.HorarioTermino &&
                    horaFim > x.HorarioInicio
                ));
        }
        public async Task CriarAgendamento(AgendamentosModel agendamento)
        {
            context.Agendamentos.Add(agendamento);
            await context.SaveChangesAsync();
        }
        public async Task InativarAgendamentos(List<AgendamentosModel> agendamentos)
        {
            foreach (AgendamentosModel agendamento in agendamentos)
            {
                agendamento.Ativo = false;
            }

            context.Agendamentos.UpdateRange(agendamentos);
            await context.SaveChangesAsync();
        }
        public async Task ApagarAgendamento(AgendamentosModel agendamento)
        {
            context.Agendamentos.Remove(agendamento);
            await context.SaveChangesAsync();
        }

        public async Task<List<AgendamentosModel>> BuscaAgendamentosConflitante(AgendamentosModel agendamento)
        {
            return await context.Agendamentos
                .Where(x => x.SalaName == agendamento.SalaName
                    && x.Data == agendamento.Data
                    && x.Ativo
                    && agendamento.HorarioInicio < x.HorarioTermino
                    && agendamento.HorarioTermino > x.HorarioInicio)
                .ToListAsync();
        }
    }
}
