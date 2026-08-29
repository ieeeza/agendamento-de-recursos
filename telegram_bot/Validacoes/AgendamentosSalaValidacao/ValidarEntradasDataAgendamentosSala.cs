using FluentValidation;

namespace telegram_bot.Validacoes.AgendamentosSalaValidacao
{
    public class ValidarEntradasDataAgendamentosSala : AbstractValidator<DateOnly>
    {
        public ValidarEntradasDataAgendamentosSala()
        {
            RuleFor(data => data)
                .NotEmpty()
                .WithMessage("A data do agendamento é obrigatória.")
                .Must(data => data != DateOnly.MinValue)
                .WithMessage("A data do agendamento é inválida.")
                .Must(data => data >= DateOnly.FromDateTime(DateTime.Now))
                .WithMessage("A data do agendamento não pode ser anterior à data atual.");
        }
    }
}
