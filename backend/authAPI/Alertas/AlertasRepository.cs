using authAPI.Alertas.Interface;
using authAPI.DataContext;
using Microsoft.EntityFrameworkCore;

namespace authAPI.Alertas
{
    public class AlertasRepository(ApplicationDbContext context) : IAlertasRepository
    {
        public async Task<List<AlertasModel>> BuscarTodosOsAlertas()
        {
            return await context.Alertas.ToListAsync();
        }
        public async Task<AlertasModel?> BuscarAlertaPorId(int id)
        {
            return await context.Alertas.FirstOrDefaultAsync(a => a.Id == id);
        }
        public async Task CriarAlertas(AlertasModel alerta)
        {
            await context.Alertas.AddAsync(alerta);
            await context.SaveChangesAsync();
        }
        public async Task DeletarAlertas(AlertasModel alerta)
        {
            context.Alertas.Remove(alerta);
            await context.SaveChangesAsync();
        }
    }
}
