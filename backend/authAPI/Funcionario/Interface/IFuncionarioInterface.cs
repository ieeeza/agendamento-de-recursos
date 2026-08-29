using authAPI.Funcionario.DTOs;
using authAPI.Funcionario.DTOs.request;
using authAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace authAPI.Funcionario.Interface
{
    public interface IFuncionarioInterface
    {
        Task<ServiceResponse<FuncionarioDataDto>> BuscarFuncionarioAdministrador(string email, string emailAdministrador);
        Task<ServiceResponse<FuncionarioRespostaPublicaDto>> BuscarFuncionarioSessao(int funcionarioId);
        Task<ServiceResponse<FuncionarioRespostaDto>> BuscarFuncionarioPelasCredenciais(FuncionarioCredenciaisDto funcionarioCredenciais);
        Task<ServiceResponse<string>> CriarFuncionario(FuncionarioCriarDto novoFuncionario);
        Task<ServiceResponse<FuncionarioModel>> AtualizarFuncionario(string email, [FromBody] FuncionarioAtualizarDto funcionarioAtualizar);
        Task<ServiceResponse<string>> AtualizarFuncionarioAdmin(FuncionarioModel funcionarioAtualizado, string emailAdmin);
        Task<ServiceResponse<FuncionarioModel>> AtualizarSenhaFuncionarioAdmin(FuncionarioCredenciaisDto funcionarioCredenciais);
        Task<ServiceResponse<string>> InativaOuAtivaFuncionario(string email, string escolha);
        Task<ServiceResponse<FuncionarioModel>> EnviarTokenResetarSenhaFuncionario(string email);
        Task<ServiceResponse<string>> ResetarSenhaFuncionario([FromBody] FuncionarioResetarSenhaDto funcionarioResetarSenha);
        Task<ServiceResponse<bool>> VerificarEmailFuncionario(string email, string token);
        Task<ServiceResponse<FuncionarioRespostaDto>> FuncionarioVerificarTokenSeisDigitos(string email, string token, string loginChallengeToken);
        Task<ServiceResponse<bool>> FuncionarioReenviarTokenSeisDigitos(string email, string? loginChallengeToken = null);
    }
}
