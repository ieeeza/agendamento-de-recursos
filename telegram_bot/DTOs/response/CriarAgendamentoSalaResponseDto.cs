using telegram_bot.Models;

namespace telegram_bot.DTOs.response
{
    public class CriarAgendamentoSalaResponseDto
    {
        public List<AgendamentosSalaModel> Criados { get; set; } = [];
        public List<AgendamentosSalaModel> Conflitados { get; set; } = [];
    }
}
