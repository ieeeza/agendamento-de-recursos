using authAPI.DataContext;
using authAPI.Exceptions;
using authAPI.Sala.Interface;
using Microsoft.EntityFrameworkCore;

namespace authAPI.Sala
{
    public class SalaRepository(ApplicationDbContext context) : ISalaRepository
    {
        public async Task<List<SalaModel>> BuscaTodasAsSalas()
        {
            return await context.Salas.ToListAsync();
        }
        public async Task<SalaModel?> BuscarSalaPorNome(string salaNome)
        {
            return await context.Salas.FirstOrDefaultAsync(x => x.SalaName == salaNome);
        }
        public async Task<List<SalaModel>> BuscaSalasDisponiveis(DateOnly data, TimeSpan horarioInicio, TimeSpan horarioFim)
        {
            return await context.Salas
                .Where(sala => !context.Agendamentos
                    .Any(y => y.SalaName == sala.SalaName &&
                        y.Data == data &&
                        y.Ativo &&
                        !(horarioFim <= y.HorarioInicio || horarioInicio >= y.HorarioTermino)))
                .ToListAsync();
        }
        public async Task<SalaModel> CriarSala(SalaModel sala)
        {
            context.Salas.Add(sala);
            await context.SaveChangesAsync();
            return sala;
        }
        public async Task<bool> ChecaSeSalaExiste(string nome)
        {
            return await context.Salas.AnyAsync(x => x.SalaName == nome);
        }
        public async Task AtualizarSala(SalaModel sala)
        {
            context.Salas.Update(sala);
            await context.SaveChangesAsync();
        }
        public async Task DeletarSala(SalaModel sala)
        {
            context.Salas.Remove(sala);
            await context.SaveChangesAsync();
        }

        public async Task ChecaSeSalaExistePorId(int id)
        {
            if (!await context.Salas.AnyAsync(x => x.Id == id))
                throw new NotFoundException("Sala não encontrada");

        }

        public async Task ChecaSeSalaExistePorNome(string nome)
        {
            if (!await context.Salas.AnyAsync(x => x.SalaName == nome))
                throw new NotFoundException("Sala não encontrada");
        }
    }
}
