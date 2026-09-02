using authAPI.AgendamentosSala.CriarAgendamentosSala.DTOs;
using authAPI.Funcionario.Interface;
using authAPI.FuncionarioFuncoes.Interface;
using authAPI.Funcoes.Interface;
using authAPI.FuncaoSala.Enums;
using authAPI.FuncaoSala.Interface;
using authAPI.FuncaoSala.Models;
using authAPI.Exceptions;
using authAPI.Security;
using authAPI.Sala;
using authAPI.Sala.Interface;

namespace authAPI.AgendamentosSala.CriarAgendamentosSala.DomainService
{
    public class VerificarCriarAgendamentoFuncao(
        ISalaRepository salaRepository,
        IFuncionarioRepositoryInterface funcionarioRepository,
        IFuncoesRepositoryInterface funcoesRepository,
        IFuncionarioFuncoesRepositoryInterface funcionarioFuncoesRepository,
        IFuncionarioFuncaoSalaPermissaoRepositoryInterface permissaoRepository,
        IFuncionarioFuncaoSalaPermitidaRepositoryInterface salaPermitidaRepository,
        CurrentUserService currentUserService
    )
    {
        public async Task Verificar(AgendamentosSalaFuncao agendamento)
        {
            await salaRepository.ChecaSeSalaExistePorNome(agendamento.SalaNome);
            Funcionario.FuncionarioModel currentUser = await currentUserService.GetRequiredUser();
            await funcionarioRepository.ChecaSeUsuarioExistePorEmail(currentUser.Name);

            if (currentUser.IsAdmin)
                return;

            Funcoes.FuncoesModel funcao = await funcoesRepository.BuscarFuncaoPeloNomeAsync(agendamento.FuncaoNome)
                ?? throw new NotFoundException("Função não encontrada.");

            await funcionarioFuncoesRepository.BuscarFuncionarioFuncao(currentUser.Name, funcao.Nome);

            FuncionarioFuncaoSalaPermissaoModel permissao = await permissaoRepository.ObterPermissaoPorFuncaoId(funcao.Id)
                ?? throw new ForbiddenException("A função não possui permissão para agendar salas.");

            if (!permissao.Ativo || !permissao.PodeAgendar)
                throw new ForbiddenException("A função não possui permissão para agendar salas.");

            if (permissao.Escopo == EscopoSalaEnum.Especificas)
            {
                SalaModel sala = await salaRepository.BuscarSalaPorNome(agendamento.SalaNome)
                    ?? throw new NotFoundException("Sala não encontrada.");
                List<FuncionarioFuncaoSalaPermitidaModel> salasPermitidas =
                    await salaPermitidaRepository.ObterSalasPorFuncionarioPermissaoId(permissao.Id);

                if (!salasPermitidas.Any(x => x.Ativo && x.SalaId == sala.Id))
                    throw new ForbiddenException("A função não possui permissão para agendar esta sala.");
            }
        }
    }
}
