namespace authAPI.Funcoes.Interface
{
    public interface IFuncoesRepositoryInterface
    {
        Task<List<FuncoesModel>> BuscarTodasAsFuncoesAsync();
        Task<FuncoesModel?> BuscarFuncaoPeloNomeAsync(string nome);
        Task<FuncoesModel?> BuscarFuncaoPeloIdAsync(int id);
        Task CriarFuncaoAsync(FuncoesModel novaFuncao);
        Task AtualizarFuncaoAsync();
        Task DeletarFuncaoAsync(FuncoesModel funcao);

        Task ChecaSeFuncaoExistePorId(int funcaoId);
    }
}
