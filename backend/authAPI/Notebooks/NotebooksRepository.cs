using authAPI.DataContext;
using authAPI.Notebooks.Interface;
using Microsoft.EntityFrameworkCore;

namespace authAPI.Notebooks
{
    public class NotebooksRepository(ApplicationDbContext context) : INotebooksRepository
    {
        public async Task<List<NotebooksModel>> BuscarTodosOsNotebooks()
        {
            return await context.Notebooks.ToListAsync();
        }
        public async Task<List<NotebooksModel>> BuscarNotebooksDisponiveis(IEnumerable<string> notebooksIndisponiveis)
        {
            return await context.Notebooks
                .Where(s => !notebooksIndisponiveis.Contains(s.Patrimonio) && s.Disponivel)
                .ToListAsync();
        }
        public async Task<NotebooksModel?> BuscarNotebookPorPatrimonio(string patrimonio)
        {
            return await context.Notebooks.FirstOrDefaultAsync(x => x.Patrimonio == patrimonio);
        }
        public async Task<bool> ChecaSeNotebookExiste(string patrimonio)
        {
            return await context.Notebooks.AnyAsync(x => x.Patrimonio == patrimonio);
        }
        public async Task CadastrarNotebook(NotebooksModel novoNotebook)
        {
            context.Notebooks.Add(novoNotebook);
            await context.SaveChangesAsync();
        }
        public async Task AlterarNotebook(NotebooksModel notebook)
        {
            context.Notebooks.Update(notebook);
            await context.SaveChangesAsync();
        }
        public async Task DeletarNotebook(NotebooksModel notebook)
        {
            context.Notebooks.Remove(notebook);
            await context.SaveChangesAsync();
        }
    }
}
