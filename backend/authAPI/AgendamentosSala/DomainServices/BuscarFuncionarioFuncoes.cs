using authAPI.FuncionarioFuncoes.Interface;

namespace authAPI.AgendamentosSala.DomainServices
{
    public class BuscarFuncionarioFuncoes(
        IFuncionarioFuncoesRepositoryInterface funcionarioFuncoesRepository)
    {
        public async Task<List<string>> BuscarEmailFuncionariosPelaFuncao(string funcaoNome)
        {
            return await funcionarioFuncoesRepository.BuscarEmailFuncionariosPelaFuncao(funcaoNome);
        }
    }
}
