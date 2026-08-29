namespace authAPI.Notebooks.Interface
{
    public interface INotebooksRepository
    {
        Task<List<NotebooksModel>> BuscarTodosOsNotebooks();
        Task<List<NotebooksModel>> BuscarNotebooksDisponiveis(IEnumerable<string> notebooksIndisponiveis);
        Task<NotebooksModel?> BuscarNotebookPorPatrimonio(string patrimonio);
        Task<bool> ChecaSeNotebookExiste(string patrimonio);
        Task CadastrarNotebook(NotebooksModel novoNotebook);
        Task AlterarNotebook(NotebooksModel notebook);
        Task DeletarNotebook(NotebooksModel notebook);
    }
}
