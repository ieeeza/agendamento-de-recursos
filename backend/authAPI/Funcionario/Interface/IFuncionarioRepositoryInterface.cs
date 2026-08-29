namespace authAPI.Funcionario.Interface
{
    public interface IFuncionarioRepositoryInterface
    {
        Task<FuncionarioModel?> BuscarUsuarioPorID(int id);
        Task<List<string>> BuscarEmailFuncionariosPorIds(List<int> ids);
        Task<FuncionarioModel?> BuscarUsuarioPorEmail(string email);
        Task<bool> ChecaSeFuncionarioExisteAtivo(string email);
        Task<bool> ChecaSeFuncionarioExisteInativo(string email);
        Task<List<string>> AdministradoresAtivos();
        Task ChecaSeUsuarioAdministrador(string email);
        Task CriarFuncionario(FuncionarioModel novoFuncionario);
        Task AtualizarUsuario(FuncionarioModel funcionario);

        Task ChecaSeUsuarioExistePorId(int id);
        Task ChecaSeUsuarioExistePorEmail(string email);
    }
}
