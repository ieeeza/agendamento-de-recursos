namespace authAPI.FuncionarioFuncoes.Interface
{
    public interface IFuncionarioFuncoesRepositoryInterface
    {
        Task<List<string>> BuscarEmailFuncionariosPelaFuncao(string funcaoNome);
        Task<List<FuncionarioFuncoesModel>> ListarFuncionariosPelaFuncaoAsync(string funcaoNome);
        Task<List<FuncionarioFuncoesModel>> ListarTodosOsFuncionariosComFuncoesAsync();
        Task<List<FuncionarioFuncoesModel>> ListarFuncoesDoFuncionario(string funcionarioEmail);
        Task<FuncionarioFuncoesModel> BuscarFuncionarioFuncao(string funcionarioEmail, string funcaoNome);
        Task CriarFuncionarioFuncao(FuncionarioFuncoesModel funcionarioFuncoes);
        Task DeletarFuncionarioFuncoes(FuncionarioFuncoesModel funcionarioFuncoes);
        Task ChecaSeFuncionarioFuncaoExistePeloId(int id);
    }
}
