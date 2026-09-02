using authAPI.Exceptions;
using authAPI.Funcionario;
using authAPI.FuncionarioFuncoes.DomainService;
using authAPI.FuncionarioFuncoes.DTOs;
using authAPI.FuncionarioFuncoes.Interface;
using authAPI.Models;
using FluentValidation;
using authAPI.Security;

namespace authAPI.FuncionarioFuncoes
{
    public class FuncionarioFuncoesService(
        IFuncionarioFuncoesRepositoryInterface funcionarioFuncoesRepository,
        IValidator<CriarFuncionarioFuncaoDto> validarEntradasAtribuirFuncao,
        VerificarAtribuirFuncaoFuncionario verificarAtribuirFuncaoFuncionario,
        CurrentUserService currentUserService
        ) : IFuncionarioFuncoesInterface
    {
        public async Task<ServiceResponse<string>> AtribuirFuncaoAoFuncionarioAsync(CriarFuncionarioFuncaoDto criarFuncionarioFuncaoDto)
        {
            await currentUserService.EnsureAdmin();

            FluentValidation.Results.ValidationResult resultado = await validarEntradasAtribuirFuncao.ValidateAsync(criarFuncionarioFuncaoDto);
            if (!resultado.IsValid) throw new BadRequestException(string.Join(" ", resultado.Errors.Select(e => e.ErrorMessage)));

            await verificarAtribuirFuncaoFuncionario.Verificar(criarFuncionarioFuncaoDto);

            FuncionarioModel funcionario = await verificarAtribuirFuncaoFuncionario.BuscarFuncionarioPorEmail(criarFuncionarioFuncaoDto.EmailFuncionario);
            FuncionarioFuncoesModel novoFuncionarioFuncao = new()
            {
                FuncionarioEmail = funcionario.Name,
                FuncaoNome = criarFuncionarioFuncaoDto.FuncaoNome,
                CriadoPorFuncionarioEmail = (await currentUserService.GetRequiredUser()).Name,
                Ativo = true
            };

            await funcionarioFuncoesRepository.CriarFuncionarioFuncao(novoFuncionarioFuncao);

            return new ServiceResponse<string>
            {
                Dados = null,
                Mensagem = "Função atribuída ao funcionário com sucesso.",
                Sucesso = true
            };
        }
        public async Task<ServiceResponse<List<FuncionarioFuncoesModel>>> ListarFuncionariosPelaFuncaoAsync(string funcaoNome)
        {
            if (funcaoNome == null || funcaoNome == "") throw new BadRequestException("Nome da função inválido.");

            FuncionarioModel currentUser = await currentUserService.GetRequiredUser();
            if (!currentUser.IsAdmin)
                await funcionarioFuncoesRepository.BuscarFuncionarioFuncao(currentUser.Name, funcaoNome);

            List<FuncionarioFuncoesModel> funcionarios = await funcionarioFuncoesRepository.ListarFuncionariosPelaFuncaoAsync(funcaoNome);

            return new ServiceResponse<List<FuncionarioFuncoesModel>>
            {
                Dados = funcionarios,
                Mensagem = "Funcionários com a função listados com sucesso.",
                Sucesso = true
            };
        }
        public async Task<ServiceResponse<List<FuncionarioFuncoesModel>>> ListarFuncoesDoFuncionario(string funcionarioEmail)
        {
            await currentUserService.EnsureSelfOrAdmin(funcionarioEmail);

            if (funcionarioEmail == null || funcionarioEmail == "") throw new BadRequestException("Email do funcionário inválido.");

            List<FuncionarioFuncoesModel> funcoesDoFuncionario =
                await funcionarioFuncoesRepository.ListarFuncoesDoFuncionario(funcionarioEmail);

            return new ServiceResponse<List<FuncionarioFuncoesModel>>
            {
                Dados = funcoesDoFuncionario,
                Mensagem = "Funções do funcionário listadas com sucesso.",
                Sucesso = true
            };
        }
        public async Task<ServiceResponse<List<FuncionarioFuncoesModel>>> ListarTodosOsFuncionariosComFuncoesAsync()
        {
            await currentUserService.EnsureAdmin();

            List<FuncionarioFuncoesModel> funcionarioComFuncoes = await funcionarioFuncoesRepository.ListarTodosOsFuncionariosComFuncoesAsync();

            return new ServiceResponse<List<FuncionarioFuncoesModel>>
            {
                Dados = funcionarioComFuncoes,
                Mensagem = "Funcionários com funções listados com sucesso.",
                Sucesso = true
            }
            ;
        }
        public async Task<ServiceResponse<string>> RemoverFuncaoDoFuncionarioAsync(string funcionarioEmail, string funcaoNome)
        {
            await currentUserService.EnsureAdmin();

            if (funcaoNome == null || funcaoNome == "") throw new BadRequestException("Nome da função inválido.");
            if (funcionarioEmail == null || funcionarioEmail == "") throw new BadRequestException("Email do funcionário inválido.");

            FuncionarioFuncoesModel funcionarioFuncoes = await funcionarioFuncoesRepository.BuscarFuncionarioFuncao(funcionarioEmail, funcaoNome);

            await funcionarioFuncoesRepository.DeletarFuncionarioFuncoes(funcionarioFuncoes);

            return new ServiceResponse<string>
            {
                Dados = null,
                Mensagem = "Função removida do funcionário com sucesso.",
                Sucesso = true
            };
        }
    }
}
