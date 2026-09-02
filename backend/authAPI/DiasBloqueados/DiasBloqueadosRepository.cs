using authAPI.DataContext;
using authAPI.DiasBloqueados.Interface;
using authAPI.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace authAPI.DiasBloqueados
{
    public class DiasBloqueadosRepository(ApplicationDbContext context) : IDiasBloqueadosRepository
    {
        public async Task<List<DiasBloqueadosModel>> BuscarTodosOsDiasBloqueados()
        {
            return await context.DiasBloqueados.Where(x => x.Ativo).ToListAsync();
        }
        public async Task<DiasBloqueadosModel?> BuscarDiaBloqueadoPorData(DateOnly data)
        {
            return await context.DiasBloqueados.FirstOrDefaultAsync(x =>
                x.Ativo && x.Data <= data && x.DataFim >= data);
        }

        public async Task<DiasBloqueadosModel?> BuscarDiaBloqueadoPorDataESalaAgendamentoSala(DateOnly data, string nomeSala)
        {
            return await context.DiasBloqueados.FirstOrDefaultAsync(x =>
                x.Ativo &&
                x.Data <= data &&
                x.DataFim >= data &&
                (x.NomeSala == nomeSala || x.NomeSala == "tudo" || x.NomeSala == "todas"));
        }

        public async Task<bool> BuscarDiaBloqueadoPorDataAgendamentoSalaNotebook(DateOnly data)
        {
            return await context.DiasBloqueados.AnyAsync(x =>
                x.Ativo &&
                x.Data <= data &&
                x.DataFim >= data &&
                (x.NomeSala == "tudo" || x.NomeSala == "notebooks"));
        }

        public async Task<bool> BuscarDiaBloqueadoPorDataAgendamentoDispositivo(DateOnly data)
        {
            return await context.DiasBloqueados.AnyAsync(x =>
                x.Ativo &&
                x.Data <= data &&
                x.DataFim >= data &&
                (x.NomeSala == "tudo" || x.NomeSala == "dispositivos"));
        }

        public async Task<DiasBloqueadosModel> BuscarDiaBloqueadoPorId(int id)
        {
            return await context.DiasBloqueados.Where(x => x.Id == id && x.Ativo).FirstOrDefaultAsync() ??
                throw new NotFoundException("Dia bloqueado não encontrado.");
        }

        public async Task<List<DateOnly>> BuscarDiasBloqueadosEntreDatas(DateOnly dataInicio, DateOnly dataFim)
        {
            List<DiasBloqueadosModel> bloqueios = await context.DiasBloqueados
                .Where(x => x.Ativo &&
                    (x.NomeSala == "tudo" || x.NomeSala == "notebooks") &&
                    x.Data <= dataFim && x.DataFim >= dataInicio)
                .ToListAsync();

            return [.. bloqueios
                .SelectMany(x => Enumerable.Range(0, x.DataFim.DayNumber - x.Data.DayNumber + 1)
                    .Select(offset => x.Data.AddDays(offset)))
                .Where(data => data >= dataInicio && data <= dataFim)
                .Distinct()
                .OrderBy(data => data)];
        }

        public async Task CriarDiaBloqueado(DiasBloqueadosModel diaBloqueado)
        {
            await context.DiasBloqueados.AddAsync(diaBloqueado);
            await context.SaveChangesAsync();
        }

        public async Task InativaDiaBloqueado(DiasBloqueadosModel diaBloqueado)
        {
            diaBloqueado.Ativo = false;
            context.DiasBloqueados.Update(diaBloqueado);
            await context.SaveChangesAsync();
        }

        public async Task ApagaDiaBloqueado(DiasBloqueadosModel diaBloqueado)
        {
            context.DiasBloqueados.Remove(diaBloqueado);
            await context.SaveChangesAsync();
        }
    }
}
