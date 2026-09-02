using authAPI.FuncaoSala.DTOs.request;
using authAPI.FuncaoSala.DTOs.response;
using authAPI.FuncaoSala.Interface;
using authAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace authAPI.FuncaoSala.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class FuncionarioFuncaoSalaPermissaoController(IFuncionarioFuncaoSalaPermissaoInterface funcionarioFuncaoSalaPermissaoInterface) : ControllerBase
    {
        [HttpGet("{funcaoId}")]
        public async Task<ActionResult<ServiceResponse<ListarFuncionarioFuncaoSalaPermissoes>>> ObterPermissaoPorFuncaoId(int funcaoId)
        {
            return Ok(await funcionarioFuncaoSalaPermissaoInterface.ObterPermissaoPorFuncaoId(funcaoId));

        }



        [HttpPost("criar")]
        public async Task<ActionResult<ServiceResponse<CriarPermissaoFuncionarioFuncaoDto>>> CriarPermissao(CriarPermissaoFuncionarioFuncaoDto request)
        {
            return Ok(await funcionarioFuncaoSalaPermissaoInterface.CriarPermissao(request));
        }
    }
}
