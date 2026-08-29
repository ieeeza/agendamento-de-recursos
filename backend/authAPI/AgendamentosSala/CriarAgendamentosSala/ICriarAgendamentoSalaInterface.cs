using authAPI.AgendamentosSala.CriarAgendamentosSala.DTOs;
using authAPI.AgendamentosSala.CriarAgendamentosSala.DTOs.response;
using authAPI.Dtos.response;
using authAPI.Models;

namespace authAPI.AgendamentosSala.CriarAgendamentosSala
{
    public interface ICriarAgendamentoSalaInterface
    {
        Task<ServiceResponse<ResultadoAgendamentoResposta>> CriarAgendamentosSala(List<AgendamentosModel> novosAgendamentos);
        Task<ServiceResponse<AgendamentosCriarFuncaoResponse>> CriarAgendamentoSalaFuncao(AgendamentosSalaFuncao agendamentos);
    }
}
