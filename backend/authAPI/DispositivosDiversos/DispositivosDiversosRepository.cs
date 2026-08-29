using authAPI.DataContext;
using authAPI.DispositivosDiversos.Interface;
using Microsoft.EntityFrameworkCore;

namespace authAPI.DispositivosDiversos
{
    public class DispositivosDiversosRepository(ApplicationDbContext context) : IDispositivosDiversosRepositoryInterface
    {
        public async Task CreateDispositivoDiversoAsync(DispositivosDiversosModel dispositivo)
        {
            await context.DispositivosDiversos.AddAsync(dispositivo);
            await context.SaveChangesAsync();
        }

        public async Task<List<DispositivosDiversosModel>> GetAllDispositivosDiversosAsync()
        {
            return await context.DispositivosDiversos.ToListAsync();
        }

        public async Task<List<DispositivosDiversosModel>> GetDispositivosDiversosDisponiveisAsync(IEnumerable<string> patrimoniosIndisponiveis)
        {
            return await context.DispositivosDiversos
                .Where(x => x.Ativo && !patrimoniosIndisponiveis.Contains(x.Patrimonio))
                .ToListAsync();
        }

        public async Task<DispositivosDiversosModel?> GetDispositivoDiversoByIdAsync(int id)
        {
            return await context.DispositivosDiversos.FindAsync(id);
        }

        public async Task<DispositivosDiversosModel?> GetDispositivoDiversoByPatrimonioAsync(string patrimonio)
        {
            return await context.DispositivosDiversos.FirstOrDefaultAsync(x => x.Patrimonio == patrimonio);
        }

        public async Task<bool> ChecaSeDispositivoDiversoExisteAtivoAsync(string patrimonio)
        {
            return await context.DispositivosDiversos.AnyAsync(x => x.Patrimonio == patrimonio && x.Ativo);
        }

        public async Task<bool> ChecaSePatrimonioExisteAsync(string patrimonio, int? ignorarId = null)
        {
            return await context.DispositivosDiversos.AnyAsync(x => x.Patrimonio == patrimonio && (!ignorarId.HasValue || x.Id != ignorarId));
        }

        public async Task InativarDispositivoDiversoAsync(DispositivosDiversosModel dispositivo)
        {
            dispositivo.Ativo = false;
            dispositivo.DataAlteracao = DateTime.UtcNow;
            context.DispositivosDiversos.Update(dispositivo);
            await context.SaveChangesAsync();
        }

        public async Task UpdateDispositivoDiversoAsync(DispositivosDiversosModel dispositivo)
        {
            context.DispositivosDiversos.Update(dispositivo);
            await context.SaveChangesAsync();
        }
    }
}
