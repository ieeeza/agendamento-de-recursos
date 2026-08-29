using FluentValidation;

namespace telegram_bot.Validacoes.AgendamentosSalaValidacao
{
    public class ValidarEntradasTextoAgendamentosSala : AbstractValidator<string>
    {
        public ValidarEntradasTextoAgendamentosSala()
        {
            RuleFor(texto => texto)
                .NotEmpty()
                .WithMessage("A descrição do agendamento não pode ser vazia.")
                .MinimumLength(10)
                .WithMessage("A descrição do agendamento deve ter no mínimo 10 caracteres.")
                .MaximumLength(200)
                .WithMessage("A descrição do agendamento deve ter no máximo 200 caracteres.");
        }
    }
}
