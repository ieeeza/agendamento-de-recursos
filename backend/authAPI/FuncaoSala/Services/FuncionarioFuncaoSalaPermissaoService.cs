using authAPI.Exceptions;
using authAPI.FuncaoSala.DomainServices;
using authAPI.FuncaoSala.DTOs.request;
using authAPI.FuncaoSala.DTOs.response;
using authAPI.FuncaoSala.Enums;
using authAPI.FuncaoSala.Interface;
using authAPI.FuncaoSala.Models;
using authAPI.Models;
using FluentValidation;
using authAPI.Security;
using authAPI.FuncionarioFuncoes.Interface;
using authAPI.Funcoes.Interface;

namespace authAPI.FuncaoSala.Services
{
    public class FuncionarioFuncaoSalaPermissaoService(
        IFuncionarioFuncaoSalaPermissaoRepositoryInterface funcionarioFuncaoSalaPermissaoRepository,
        IFuncionarioFuncaoSalaPermitidaRepositoryInterface funcionarioFuncaoSalaPermitidaRepository,
        IValidator<CriarPermissaoFuncionarioFuncaoDto> validador,
        VerificarCriarFuncionarioFuncaoSalaPermissao verificarCriarFuncionarioFuncaoSalaPermissao,
        CurrentUserService currentUserService,
        IFuncoesRepositoryInterface funcoesRepository,
        IFuncionarioFuncoesRepositoryInterface funcionarioFuncoesRepository
        ) : IFuncionarioFuncaoSalaPermissaoInterface
    {
        public async Task<ServiceResponse<CriarPermissaoFuncionarioFuncaoDto>> CriarPermissao(CriarPermissaoFuncionarioFuncaoDto request)
        {
            await currentUserService.EnsureAdmin();

            FluentValidation.Results.ValidationResult resultadoValidacao = await validador.ValidateAsync(request);
            if (!resultadoValidacao.IsValid)
                throw new BadRequestException(string.Join(" ", resultadoValidacao.Errors.Select(e => e.ErrorMessage)));

            await verificarCriarFuncionarioFuncaoSalaPermissao.VerificarCriarPermissao(request);

            FuncionarioFuncaoSalaPermissaoModel novaPermissao = new()
            {
                FuncaoId = request.FuncaoId,
                Escopo = request.Escopo,
                PodeVisualizar = request.PodeVisualizar,
                PodeAgendar = request.PodeAgendar,
                PodeCancelar = request.PodeCancelar,
            };

            if (request.Escopo == EscopoSalaEnum.Especificas)
            {
                novaPermissao.SalasPermitidas = [.. request.SalaIds
                    .Distinct()
                    .Select(salaId => new FuncionarioFuncaoSalaPermitidaModel
                    {
                        SalaId = salaId,
                        Ativo = true
                    })];
            }

            await funcionarioFuncaoSalaPermissaoRepository.CriarPermissao(novaPermissao);

            return new ServiceResponse<CriarPermissaoFuncionarioFuncaoDto>()
            {
                Dados = request,
                Mensagem = "Permissão criada com sucesso!",
                Sucesso = true
            };
        }
        public async Task<ServiceResponse<ListarFuncionarioFuncaoSalaPermissoes>> ObterPermissaoPorFuncaoId(int funcaoId)
        {
            if (funcaoId < 0)
                throw new BadRequestException("O ID da função deve ser válido!");

            authAPI.Funcionario.FuncionarioModel currentUser = await currentUserService.GetRequiredUser();
            if (!currentUser.IsAdmin)
            {
                Funcoes.FuncoesModel funcao = await funcoesRepository.BuscarFuncaoPeloIdAsync(funcaoId)
                    ?? throw new NotFoundException("Função não encontrada.");
                await funcionarioFuncoesRepository.BuscarFuncionarioFuncao(currentUser.Name, funcao.Nome);
            }

            FuncionarioFuncaoSalaPermissaoModel permissao =
                await funcionarioFuncaoSalaPermissaoRepository.ObterPermissaoPorFuncaoId(funcaoId) ??
                throw new NotFoundException("Permissão não encontrada para a função especificada.");


            if (permissao.Escopo == EscopoSalaEnum.Especificas)
            {
                permissao.SalasPermitidas = await funcionarioFuncaoSalaPermitidaRepository.ObterSalasPorFuncionarioPermissaoId(permissao.Id);
            }
            else
            {
                permissao.SalasPermitidas = [];
            }


            ListarFuncionarioFuncaoSalaPermissoes permissoesResponse = new()
            {
                Id = permissao.Id,
                FuncaoId = permissao.FuncaoId,
                Escopo = permissao.Escopo,
                PodeVisualizar = permissao.PodeVisualizar,
                PodeAgendar = permissao.PodeAgendar,
                PodeCancelar = permissao.PodeCancelar,
                Ativo = permissao.Ativo,
                SalaIds = [.. permissao.SalasPermitidas.Select(sala => sala.SalaId)]
            };



            return new ServiceResponse<ListarFuncionarioFuncaoSalaPermissoes>()
            {
                Dados = permissoesResponse,
                Mensagem = "Permissões do funcionário obtidas com sucesso!",
                Sucesso = true
            };
        }
    }
}
