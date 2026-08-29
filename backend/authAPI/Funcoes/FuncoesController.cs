using authAPI.Funcoes.Dtos;
using authAPI.Funcoes.Interface;
using authAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace authAPI.Funcoes
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class FuncoesController(IFuncoesServiceInterface funcoesServiceInterface) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<ServiceResponse<List<FuncoesModel>>>> BuscarTodasAsFuncoesAsync()
        {
            return Ok(await funcoesServiceInterface.BuscarTodasAsFuncoesAsync());
        }
        [HttpGet("{nome}")]
        public async Task<ActionResult<ServiceResponse<FuncoesModel>>> BuscarFuncaoPeloNomeAsync(string nome)
        {
            return Ok(await funcoesServiceInterface.BuscarFuncaoPeloNomeAsync(nome));
        }

        [HttpGet("dados/{funcaoNome}")]
        public async Task<ActionResult<ServiceResponse<DadosFuncoesDto>>> BuscarDadosFuncoes(string funcaoNome)
        {
            return Ok(await funcoesServiceInterface.BuscarDadosFuncoes(funcaoNome));
        }

        [HttpPost("criar")]
        public async Task<ActionResult<ServiceResponse<string>>> CriarFuncaoAsync(FuncoesModel novaFuncao)
        {
            return Ok(await funcoesServiceInterface.CriarFuncaoAsync(novaFuncao));
        }

        [HttpPost("atualizar/{nome}")]
        public async Task<ActionResult<ServiceResponse<string>>> AtualizarFuncaoAsync(string nome, FuncoesModel funcaoAtualizada)
        {
            return Ok(await funcoesServiceInterface.AtualizarFuncaoAsync(nome, funcaoAtualizada));
        }

        [HttpPost("deletar/{id}")]
        public async Task<ActionResult<ServiceResponse<string>>> DeletarFuncaoAsync(int id)
        {
            return Ok(await funcoesServiceInterface.DeletarFuncaoAsync(id));
        }
    }
}
