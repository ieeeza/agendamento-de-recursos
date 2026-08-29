using FluentValidation;

namespace telegram_bot.Validacoes.AgendamentosSalaValidacao
{
    public class ValidarEntradasHoraAgendamentosSala : AbstractValidator<TimeOnly>
    {
        public ValidarEntradasHoraAgendamentosSala()
        {
            RuleFor(hora => hora)
                .NotEmpty()
                .WithMessage("O horário é obrigatório.")
                .Must(hora => hora != TimeOnly.MinValue)
                .WithMessage("O horário é inválido.");
        }
    }
}
