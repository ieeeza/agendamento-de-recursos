using authAPI.DataContext;
using authAPI.Exceptions;
using authAPI.FuncaoSala.Interface;
using authAPI.FuncaoSala.Models;
using Microsoft.EntityFrameworkCore;

namespace authAPI.FuncaoSala.Repositorys
{
    public class FuncionarioFuncaoSalaPermissaoRepository(ApplicationDbContext context) : IFuncionarioFuncaoSalaPermissaoRepositoryInterface
    {
        public async Task CriarPermissao(FuncionarioFuncaoSalaPermissaoModel model)
        {
            context.FuncionarioFuncaoSalaPermissoes.Add(model);
            await context.SaveChangesAsync();
        }

        public async Task<List<FuncionarioFuncaoSalaPermissaoModel>> ObterPermissoesDoFuncionarioPorId(int id)
        {
            return await context.FuncionarioFuncaoSalaPermissoes.Where(p => p.FuncaoId == id).ToListAsync();
        }

        public async Task ChecaSePermissaoSalaJaExistePorFuncaoId(int FuncaoId)
        {
            if (await context.FuncionarioFuncaoSalaPermissoes.AnyAsync(p => p.FuncaoId == FuncaoId))
                throw new BadRequestException("Permissão para esta função já existe");
        }

        public async Task DeletarPermissao(FuncionarioFuncaoSalaPermissaoModel funcaoSalaPermissao)
        {
            context.FuncionarioFuncaoSalaPermissoes.Remove(funcaoSalaPermissao);
            await context.SaveChangesAsync();
        }

        public async Task<FuncionarioFuncaoSalaPermissaoModel?> ObterPermissaoPorFuncaoId(int funcaoId)
        {
            return await context.FuncionarioFuncaoSalaPermissoes.Where(p => p.FuncaoId == funcaoId).FirstOrDefaultAsync();
        }
    }
}
