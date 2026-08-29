using authAPI.FuncionarioFuncoes.DTOs;
using authAPI.FuncionarioFuncoes.Interface;
using authAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace authAPI.FuncionarioFuncoes
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class FuncionarioFuncoesController(IFuncionarioFuncoesInterface funcionarioFuncoesInterface) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<ServiceResponse<List<FuncionarioFuncoesModel>>>> ListarTodosOsFuncionariosComFuncoesAsync()
        {
            return Ok(await funcionarioFuncoesInterface.ListarTodosOsFuncionariosComFuncoesAsync());
        }

        [HttpGet("{funcionarioEmail}")]
        public async Task<ActionResult<ServiceResponse<FuncionarioFuncoesModel>>> ListarFuncoesDoFuncionario(string funcionarioEmail)
        {
            return Ok(await funcionarioFuncoesInterface.ListarFuncoesDoFuncionario(funcionarioEmail));
        }

        [HttpGet("funcoes/{funcaoNome}")]
        public async Task<ActionResult<ServiceResponse<FuncionarioFuncoesModel>>> ListarFuncionariosQuePossuemAFuncao(string funcaoNome)
        {
            return Ok(await funcionarioFuncoesInterface.ListarFuncionariosPelaFuncaoAsync(funcaoNome));
        }

        [HttpPost("adicionar")]
        public async Task<ActionResult<ServiceResponse<string>>> AdicionarFuncaoAoFuncionario([FromBody] CriarFuncionarioFuncaoDto criarFuncionarioFuncaoDto)
        {
            return Ok(await funcionarioFuncoesInterface.AtribuirFuncaoAoFuncionarioAsync(criarFuncionarioFuncaoDto));
        }

        [HttpPost("remover")]
        public async Task<ActionResult<ServiceResponse<string>>> RemoverFuncaoDoFuncionarioAsync(string funcionarioEmail, string funcaoNome)
        {
            return Ok(await funcionarioFuncoesInterface.RemoverFuncaoDoFuncionarioAsync(funcionarioEmail, funcaoNome));
        }
    }
}
