using authAPI.Funcoes.Interface;

namespace authAPI.Funcoes.DomainServices
{
    public class CriarFuncaoVerificação(IFuncoesRepositoryInterface funcoesRepository)
    {
        public async Task<string> Verificar(FuncoesModel novaFuncao)
        {
            FuncoesModel? funcao = await funcoesRepository.BuscarFuncaoPeloNomeAsync(novaFuncao.Nome);

            if (funcao != null)
                return "Já existe uma função com esse nome.";

            return "Ok";
        }
    }
}
