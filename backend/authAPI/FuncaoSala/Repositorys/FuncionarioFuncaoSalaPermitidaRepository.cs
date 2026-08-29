using authAPI.DataContext;
using authAPI.FuncaoSala.Interface;
using authAPI.FuncaoSala.Models;
using Microsoft.EntityFrameworkCore;

namespace authAPI.FuncaoSala.Repositorys
{
    public class FuncionarioFuncaoSalaPermitidaRepository(ApplicationDbContext context) : IFuncionarioFuncaoSalaPermitidaRepositoryInterface
    {
        public async Task<List<FuncionarioFuncaoSalaPermitidaModel>> ObterSalasPorFuncionarioPermissaoId(int id)
        {
            return await context.FuncionarioFuncaoSalasPermitidas.Where
                (x => x.FuncionarioFuncaoSalaPermissaoId == id && x.Ativo)
                .Include(x => x.Sala)
                .ToListAsync();
        }
    }
}
