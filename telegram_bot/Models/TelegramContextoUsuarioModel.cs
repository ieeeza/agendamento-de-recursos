using telegram_bot.Enums;

namespace telegram_bot.Models;

public class TelegramContextoUsuarioModel
{
    public long ChatId { get; set; }
    public int? UsuarioId { get; set; }
    public string? Email { get; set; }

    public string? AuthCookieHeader { get; set; }

    public EstadoAutenticacaoEnums EstadoAutenticacao { get; set; } = 0;
    public EstadoAgendamentoSalaEnums EstadoAgendamento { get; set; } = 0;
    public EstadoAgendamentoNotebooksEnums EstadoAgendamentoNotebooks { get; set; } = 0;

    public int? MensagemPedindoEmail { get; set; }
    public int? MensagemPendindoSenha { get; set; }

    public required string SalaNomeSelecionadaAgendamento { get; set; }
    public DateOnly DataAgendamentoSala { get; set; }
    public TimeOnly HoraInicioAgendamentoSala { get; set; }
    public TimeOnly HoraFimAgendamentoSala { get; set; }
    public bool SuporteSomAgendamentoSala { get; set; }
    public required string DescricaoAgendamentoSala { get; set; }

    public List<string> PatrimoniosNotebooksAgendamentos { get; set; } = [];
    public DateOnly DataAgendamentosNotebooks { get; set; }
    public TimeOnly HoraInicioAgendamentoNotebooks { get; set; }
    public TimeOnly HoraFimAgendamentoNotebooks { get; set; }
    public required string DescricaoAgendamentoNotebooks { get; set; }

    public List<int> MessageIdsToDeleteSession { get; set; } = [];
}
