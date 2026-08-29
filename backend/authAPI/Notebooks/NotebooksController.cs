using authAPI.Models;
using authAPI.Notebooks.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace authAPI.Notebooks
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class NotebooksController(INotebooksInterface notebooksInterface) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<ServiceResponse<List<NotebooksModel>>>> BuscarTodosOsNotebooks()
        {
            return Ok(await notebooksInterface.BuscarTodosOsNotebooks());
        }

        [HttpGet("buscar/{patrimonio}")]
        public async Task<ActionResult<ServiceResponse<NotebooksModel>>> BuscarNotebooksPorPatrimonio(string patrimonio)
        {
            return Ok(await notebooksInterface.BuscarNotebooksPorPatrimonio(patrimonio));
        }

        [HttpGet("disponivel/varios-dias")]
        public async Task<ActionResult<ServiceResponse<List<NotebooksModel>>>> BuscarDisponabilidadeDeAgendamentoVariosDias(DateOnly data, DateOnly dataEntrega)
        {
            return Ok(await notebooksInterface.BuscarDisponabilidadeDeAgendamentoVariosDias(data, dataEntrega));
        }

        [HttpGet("disponivel/dia-unico")]
        public async Task<ActionResult<ServiceResponse<List<NotebooksModel>>>> BuscarDisponabilidadeDeAgendamentoDia(DateOnly data, TimeSpan horarioInicio, TimeSpan horarioFim)
        {
            return Ok(await notebooksInterface.BuscarDisponabilidadeDeAgendamentoDia(data, horarioInicio, horarioFim));
        }

        [HttpPost("cadastrar")]
        public async Task<ActionResult<ServiceResponse<NotebooksModel>>> CadastrarNotebook(NotebooksModel novoNotebook)
        {
            return Ok(await notebooksInterface.CadastrarNotebook(novoNotebook));
        }

        [HttpPost("alterar/{patrimonio}")]
        public async Task<ActionResult<ServiceResponse<NotebooksModel>>> AlterarNotebook(string patrimonio, NotebooksModel alteradoNotebook)
        {
            return Ok(await notebooksInterface.AlterarNotebook(patrimonio, alteradoNotebook));
        }

        [HttpPost("apagar")]
        public async Task<ActionResult<ServiceResponse<NotebooksModel>>> DeletarNotebook([FromQuery] string patrimonio)
        {
            return Ok(await notebooksInterface.DeletarNotebook(patrimonio));
        }

        [HttpPost("estado")]
        public async Task<ActionResult<ServiceResponse<NotebooksModel>>> MudarDisponibilidadeNotebook(
            [FromQuery] bool disponivel,
            [FromQuery] string patrimonio)
        {
            return Ok(await notebooksInterface.MudarDisponibilidadeNotebook(disponivel, patrimonio));
        }
    }
}
