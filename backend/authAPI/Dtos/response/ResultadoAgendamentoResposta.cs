using authAPI.AgendamentosSala;

namespace authAPI.Dtos.response
{
    public class ResultadoAgendamentoResposta
    {
        public List<AgendamentosModel> Criados { get; set; } = [];
        public List<AgendamentosModel> Conflitados { get; set; } = [];
    }
}
