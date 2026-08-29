using authAPI.DataContext;
using authAPI.Exceptions;
using authAPI.FuncionarioFuncoes.Interface;
using Microsoft.EntityFrameworkCore;

namespace authAPI.FuncionarioFuncoes
{
    public class FuncionarioFuncoesRepository(ApplicationDbContext context) : IFuncionarioFuncoesRepositoryInterface
    {
        public async Task DeletarFuncionarioFuncoes(FuncionarioFuncoesModel funcionarioFuncoes)
        {
            context.FuncionarioFuncoes.Remove(funcionarioFuncoes);
            await context.SaveChangesAsync();
        }
        public async Task<List<FuncionarioFuncoesModel>> ListarFuncoesDoFuncionario(string funcionarioEmail)
        {
            return await context.FuncionarioFuncoes
                .Where(f => f.FuncionarioEmail == funcionarioEmail && f.Ativo)
                .ToListAsync();
        }
        public async Task<List<FuncionarioFuncoesModel>> ListarTodosOsFuncionariosComFuncoesAsync()
        {
            return await context.FuncionarioFuncoes
                .Where(f => f.Ativo)
                .ToListAsync();
        }
        public async Task CriarFuncionarioFuncao(FuncionarioFuncoesModel funcionarioFuncoes)
        {
            context.FuncionarioFuncoes.Add(funcionarioFuncoes);
            await context.SaveChangesAsync();
        }
        public async Task<FuncionarioFuncoesModel> BuscarFuncionarioFuncao(string funcionarioEmail, string funcaoNome)
        {
            return await context.FuncionarioFuncoes
                .FirstOrDefaultAsync(f => f.FuncionarioEmail == funcionarioEmail && f.FuncaoNome == funcaoNome && f.Ativo)
                ?? throw new BadRequestException("Funcionário ou função não encontrados.");
        }
        public Task<List<FuncionarioFuncoesModel>> ListarFuncionariosPelaFuncaoAsync(string funcaoNome)
        {
            return context.FuncionarioFuncoes
                .Where(f => f.FuncaoNome == funcaoNome && f.Ativo)
                .ToListAsync();
        }
        public async Task<List<string>> BuscarEmailFuncionariosPelaFuncao(string funcaoNome)
        {
            return await context.FuncionarioFuncoes
                .Where(ff => ff.FuncaoNome == funcaoNome && ff.Ativo)
                .Join(
                    context.Funcionarios,
                    ff => ff.FuncionarioEmail,
                    f => f.Name,
                    (ff, f) => f.Name
                )
                .Distinct()
                .ToListAsync();
        }

        public async Task ChecaSeFuncionarioFuncaoExistePeloId(int id)
        {
            if (!await context.FuncionarioFuncoes.AnyAsync(f => f.Id == id))
                throw new BadRequestException("Funcionário função não encontrados.");
        }
    }
}
