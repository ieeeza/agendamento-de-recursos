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
            return await context.DiasBloqueados.Where(x => x.Data == data && x.Ativo).FirstOrDefaultAsync();
        }

        public async Task<DiasBloqueadosModel?> BuscarDiaBloqueadoPorDataESalaAgendamentoSala(DateOnly data, string nomeSala)
        {
            return await context.DiasBloqueados.Where(
                x => x.Data == data && x.NomeSala == nomeSala && x.Ativo
                || (x.Data == data && x.NomeSala == "tudo" && x.Ativo)
                || (x.Data == data && x.NomeSala == "todas" && x.Ativo))
            .FirstOrDefaultAsync();
        }

        public async Task<bool> BuscarDiaBloqueadoPorDataAgendamentoSalaNotebook(DateOnly data)
        {
            return await context.DiasBloqueados.AnyAsync(x => x.Data == data && x.DataFim >= data && x.NomeSala == "tudo" && x.Ativo
                || (x.Data == data && x.NomeSala == "notebooks" && x.Ativo));
        }

        public async Task<DiasBloqueadosModel> BuscarDiaBloqueadoPorId(int id)
        {
            return await context.DiasBloqueados.Where(x => x.Id == id && x.Ativo).FirstOrDefaultAsync() ??
                throw new NotFoundException("Dia bloqueado não encontrado.");
        }

        public async Task<List<DateOnly>> BuscarDiasBloqueadosEntreDatas(DateOnly dataInicio, DateOnly dataFim)
        {
            return await context.DiasBloqueados.Where(x => x.Ativo &&
                ((x.Data >= dataInicio && x.Data <= dataFim)
                || (x.DataFim >= dataInicio && x.DataFim <= dataFim)
                || (x.Data < dataInicio && x.DataFim > dataFim))
            ).Select(x => x.Data).ToListAsync();
        }

        public async Task<bool> VerificarSeDataSobrepoe(DateOnly data)
        {
            return await context.DiasBloqueados.AnyAsync(x => x.Ativo &&
            (x.Data == data || (x.Data < data && x.DataFim >= data)));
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
