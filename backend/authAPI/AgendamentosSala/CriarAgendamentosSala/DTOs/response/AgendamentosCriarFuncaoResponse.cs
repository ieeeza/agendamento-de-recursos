namespace authAPI.AgendamentosSala.CriarAgendamentosSala.DTOs.response
{
    public class AgendamentosCriarFuncaoResponse
    {
        public List<AgendamentosModel> Criados { get; set; } = [];
        public List<AgendamentosModel> Conflitados { get; set; } = [];
        public List<AgendamentosModel> ConflitosDeHorarios {  get; set; } = [];
    }
}
