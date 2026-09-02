using authAPI.Exceptions;
using authAPI.FuncaoSala.Enums;
using authAPI.FuncaoSala.Interface;
using authAPI.FuncaoSala.Models;
using authAPI.FuncionarioFuncoes;
using authAPI.FuncionarioFuncoes.Interface;
using authAPI.Funcoes.DomainServices;
using authAPI.Funcoes.Dtos;
using authAPI.Funcoes.Interface;
using authAPI.Models;
using FluentValidation;
using authAPI.Security;

namespace authAPI.Funcoes
{
    public class FuncoesService(
        IFuncoesRepositoryInterface funcoesRepository,
        IFuncionarioFuncoesRepositoryInterface funcionarioFuncoesRepository,
        IFuncionarioFuncaoSalaPermissaoRepositoryInterface funcionarioFuncaoSalaPermissaoRepository,
        IFuncionarioFuncaoSalaPermitidaRepositoryInterface funcionarioFuncaoSalaPermitidaRepository,
        IValidator<FuncoesModel> funcoesValidator,
        CriarFuncaoVerificação criarFuncaoVerificação,
        CurrentUserService currentUserService
    ) : IFuncoesServiceInterface
    {
        public async Task<ServiceResponse<string>> AtualizarFuncaoAsync(string nome, FuncoesModel funcaoAtualizada)
        {
            await currentUserService.EnsureAdmin();

            if (funcaoAtualizada == null)
                throw new BadRequestException("Os dados não podem ser nulos.");

            FluentValidation.Results.ValidationResult resultado = funcoesValidator.Validate(funcaoAtualizada);

            if (!resultado.IsValid)
                throw new BadRequestException(string.Join(" | ", resultado.Errors.Select(e => e.ErrorMessage)));

            FuncoesModel funcao = await funcoesRepository.BuscarFuncaoPeloNomeAsync(nome)
                ?? throw new NotFoundException("Funcão não encontrada");

            funcao.Nome = funcaoAtualizada.Nome;
            funcao.Descricao = funcaoAtualizada.Descricao;
            funcao.Nivel = funcaoAtualizada.Nivel;
            funcao.Modulo = funcaoAtualizada.Modulo;



            await funcoesRepository.AtualizarFuncaoAsync();

            return new ServiceResponse<string>
            {
                Dados = null,
                Mensagem = "Função atualizada com sucesso",
                Sucesso = true
            };
        }
        public async Task<ServiceResponse<DadosFuncoesDto>> BuscarDadosFuncoes(string funcaoNome)
        {
            if (funcaoNome == null)
                throw new BadRequestException("O nome da função não pode ser nulo.");

            FuncoesModel funcao = await funcoesRepository.BuscarFuncaoPeloNomeAsync(funcaoNome)
                ?? throw new NotFoundException("Função não encontrada");

            Funcionario.FuncionarioModel currentUser = await currentUserService.GetRequiredUser();
            if (!currentUser.IsAdmin)
                await funcionarioFuncoesRepository.BuscarFuncionarioFuncao(currentUser.Name, funcao.Nome);

            List<FuncionarioFuncoesModel> funcionariosComAFuncao = await funcionarioFuncoesRepository.ListarFuncionariosPelaFuncaoAsync(funcao.Nome);

            FuncionarioFuncaoSalaPermissaoModel funcionarioFuncaoSala = await funcionarioFuncaoSalaPermissaoRepository.ObterPermissaoPorFuncaoId(funcao.Id)
                ?? throw new NotFoundException("Permissão não encontrada para a função especificada.");

            if (funcionarioFuncaoSala.Escopo == EscopoSalaEnum.Especificas)
            {
                funcionarioFuncaoSala.SalasPermitidas = await funcionarioFuncaoSalaPermitidaRepository.ObterSalasPorFuncionarioPermissaoId(funcionarioFuncaoSala.Id);
            }
            else
            {
                funcionarioFuncaoSala.SalasPermitidas = [];
            }

            DadosFuncoesDto dadosFuncoes = new()
            {
                FuncaoId = funcao.Id,
                FuncionarioFuncoes = funcionariosComAFuncao,
                FuncionarioFuncaoSala = funcionarioFuncaoSala
            };

            return new ServiceResponse<DadosFuncoesDto>
            {
                Dados = dadosFuncoes,
                Mensagem = "Dados da função obtidos com sucesso",
                Sucesso = true
            };
        }
        public async Task<ServiceResponse<FuncoesModel>> BuscarFuncaoPeloNomeAsync(string nome)
        {
            if (string.IsNullOrEmpty(nome))
                throw new BadRequestException("O nome da função não pode ser vazio.");

            FuncoesModel? funcao = await funcoesRepository.BuscarFuncaoPeloNomeAsync(nome);

            return new ServiceResponse<FuncoesModel>
            {
                Dados = funcao,
                Mensagem = "Função buscada com sucesso",
                Sucesso = true
            };
        }
        public async Task<ServiceResponse<List<FuncoesModel>>> BuscarTodasAsFuncoesAsync()
        {
            List<FuncoesModel> funcoes = await funcoesRepository.BuscarTodasAsFuncoesAsync();

            return new ServiceResponse<List<FuncoesModel>>
            {
                Dados = funcoes,
                Mensagem = "Funções buscadas com sucesso",
                Sucesso = true
            };
        }
        public async Task<ServiceResponse<string>> CriarFuncaoAsync(FuncoesModel novaFuncao)
        {
            await currentUserService.EnsureAdmin();

            FluentValidation.Results.ValidationResult resultado = await funcoesValidator.ValidateAsync(novaFuncao);

            if (!resultado.IsValid)
                throw new BadRequestException(string.Join(" | ", resultado.Errors.Select(e => e.ErrorMessage)));

            string varificacao = await criarFuncaoVerificação.Verificar(novaFuncao);

            if (varificacao != "Ok")
            {
                return new ServiceResponse<string>
                {
                    Dados = null,
                    Mensagem = varificacao,
                    Sucesso = false
                };
            }

            await funcoesRepository.CriarFuncaoAsync(novaFuncao);

            return new ServiceResponse<string>
            {
                Dados = null,
                Mensagem = "Função criada com sucesso",
                Sucesso = true
            };
        }
        public async Task<ServiceResponse<string>> DeletarFuncaoAsync(int id)
        {
            await currentUserService.EnsureAdmin();

            if (id <= 0)
                throw new BadRequestException("O ID da função não pode ser inválido.");

            FuncoesModel funcao = await funcoesRepository.BuscarFuncaoPeloIdAsync(id)
                ?? throw new NotFoundException("Função não encontrada");

            List<FuncionarioFuncoesModel> funcionariosComAFuncao = await funcionarioFuncoesRepository.ListarFuncionariosPelaFuncaoAsync(funcao.Nome);
            List<FuncionarioFuncaoSalaPermissaoModel> salaPermissaoModels = await funcionarioFuncaoSalaPermissaoRepository.ObterPermissoesDoFuncionarioPorId(funcao.Id);

            foreach (FuncionarioFuncaoSalaPermissaoModel salaPermissao in salaPermissaoModels)
            {
                await funcionarioFuncaoSalaPermissaoRepository.DeletarPermissao(salaPermissao);
            }

            foreach (FuncionarioFuncoesModel funcionario in funcionariosComAFuncao)
            {
                await funcionarioFuncoesRepository.DeletarFuncionarioFuncoes(funcionario);
            }

            await funcoesRepository.DeletarFuncaoAsync(funcao);

            return new ServiceResponse<string>
            {
                Dados = null,
                Mensagem = "Função deletada com sucesso",
                Sucesso = true
            };
        }
    }
}
