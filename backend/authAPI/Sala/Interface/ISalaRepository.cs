namespace authAPI.Sala.Interface
{
    public interface ISalaRepository
    {
        Task<List<SalaModel>> BuscaTodasAsSalas();
        Task<SalaModel?> BuscarSalaPorNome(string salaNome);
        Task<List<SalaModel>> BuscaSalasDisponiveis(DateOnly data, TimeSpan horarioInicio, TimeSpan horarioFim);
        Task<bool> ChecaSeSalaExiste(string nome);
        Task ChecaSeSalaExistePorNome(string nome);
        Task ChecaSeSalaExistePorId(int id);
        Task<SalaModel> CriarSala(SalaModel sala);
        Task AtualizarSala(SalaModel sala);
        Task DeletarSala(SalaModel sala);
    }
}
