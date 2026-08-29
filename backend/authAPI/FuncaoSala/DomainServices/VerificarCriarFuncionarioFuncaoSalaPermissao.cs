using authAPI.Exceptions;
using authAPI.FuncaoSala.DTOs.request;
using authAPI.FuncaoSala.Interface;
using authAPI.Funcoes.Interface;
using authAPI.Sala.Interface;

namespace authAPI.FuncaoSala.DomainServices
{
    public class VerificarCriarFuncionarioFuncaoSalaPermissao(
        IFuncoesRepositoryInterface funcoesRepository,
        ISalaRepository salaRepository,
        IFuncionarioFuncaoSalaPermissaoRepositoryInterface funcionarioFuncaoSalaPermissaoRepository)
    {
        public async Task VerificarCriarPermissao(CriarPermissaoFuncionarioFuncaoDto request)
        {
            await funcionarioFuncaoSalaPermissaoRepository.ChecaSePermissaoSalaJaExistePorFuncaoId(request.FuncaoId);
            await funcoesRepository.ChecaSeFuncaoExistePorId(request.FuncaoId);

            foreach (int salaId in request.SalaIds)
            {
                await salaRepository.ChecaSeSalaExistePorId(salaId);
            }
        }

        public async Task VerificaSeFuncaoExistePorId(int funcaoId)
        {
            await funcoesRepository.ChecaSeFuncaoExistePorId(funcaoId);
        }
    }
}
