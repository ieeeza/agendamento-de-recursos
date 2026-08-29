using authAPI.DataContext;
using authAPI.Exceptions;
using authAPI.Funcoes.Interface;
using Microsoft.EntityFrameworkCore;

namespace authAPI.Funcoes
{
    public class FuncoesRepository(ApplicationDbContext context) : IFuncoesRepositoryInterface
    {
        public async Task AtualizarFuncaoAsync()
        {
            await context.SaveChangesAsync();
        }

        public async Task<FuncoesModel?> BuscarFuncaoPeloIdAsync(int id)
        {
            return await context.Funcoes.FirstOrDefaultAsync(f => f.Id == id);
        }

        public async Task<FuncoesModel?> BuscarFuncaoPeloNomeAsync(string nome)
        {
            return await context.Funcoes.FirstOrDefaultAsync(f => f.Nome == nome);
        }

        public async Task<List<FuncoesModel>> BuscarTodasAsFuncoesAsync()
        {
            return await context.Funcoes.ToListAsync();
        }

        public async Task ChecaSeFuncaoExistePorId(int funcaoId)
        {
            if (!await context.Funcoes.AnyAsync(f => f.Id == funcaoId))
                throw new NotFoundException($"Função com ID '{funcaoId}' não encontrada.");
        }

        public async Task CriarFuncaoAsync(FuncoesModel novaFuncao)
        {
            context.Funcoes.Add(novaFuncao);
            await context.SaveChangesAsync();
        }

        public async Task DeletarFuncaoAsync(FuncoesModel funcao)
        {
            context.Funcoes.Remove(funcao);
            await context.SaveChangesAsync();
        }
    }
}
