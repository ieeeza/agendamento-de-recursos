using authAPI.Exceptions;
using authAPI.Funcionario;
using authAPI.Funcionario.Interface;
using authAPI.FuncionarioFuncoes.DTOs;
using authAPI.Funcoes.Interface;

namespace authAPI.FuncionarioFuncoes.DomainService
{
    public class VerificarAtribuirFuncaoFuncionario(
        IFuncionarioRepositoryInterface funcionarioRepositoryInterface,
        IFuncoesRepositoryInterface funcoesRepositoryInterface
        )
    {
        public async Task Verificar(CriarFuncionarioFuncaoDto criarFuncionarioFuncaoDto)
        {
            await funcionarioRepositoryInterface.ChecaSeUsuarioExistePorEmail(criarFuncionarioFuncaoDto.CriadoPorFuncionarioEmail);
            await funcoesRepositoryInterface.BuscarFuncaoPeloNomeAsync(criarFuncionarioFuncaoDto.FuncaoNome);
        }

        public async Task<FuncionarioModel> BuscarFuncionarioPorEmail(string emailFuncionario)
        {
            FuncionarioModel funcionario = await funcionarioRepositoryInterface.BuscarUsuarioPorEmail(emailFuncionario)
                ?? throw new BadRequestException("Funcionário com o email fornecido não encontrado.");

            return funcionario;
        }

        public async Task<List<FuncionarioModel>> BuscarFuncionariosPeloId(List<int> ids)
        {
            List<FuncionarioModel> funcionarios = [];

            foreach (int id in ids)
            {
                FuncionarioModel funcionario = await funcionarioRepositoryInterface.BuscarUsuarioPorID(id)
                    ?? throw new BadRequestException("Funcionário com o ID fornecido não encontrado.");
                funcionarios.Add(funcionario);
            }

            return funcionarios;
        }
    }
}
