using FluentValidation;

namespace authAPI.AgendamentosNotebooksDesejado.Validadores
{
    public class ValidarEntradas : AbstractValidator<AgendamentosNotebooksDesejadoModel>
    {
        public ValidarEntradas()
        {

            RuleFor(x => x.FuncionarioName)
                .NotEmpty()
                .WithMessage("O nome do funcionário é obrigatório.")
                .MaximumLength(150)
                .WithMessage("O nome do funcionário deve ter no máximo 150 caracteres.");

            RuleFor(x => x.NotebookPatrimonio)
                .NotEmpty()
                .WithMessage("O patrimônio do notebook é obrigatório.")
                .MaximumLength(100)
                .WithMessage("O patrimônio do notebook deve ter no máximo 100 caracteres.");

            RuleFor(x => x.Descricao)
                .NotEmpty()
                .WithMessage("A descrição é obrigatória.")
                .MaximumLength(500)
                .WithMessage("A descrição deve ter no máximo 500 caracteres.");

            RuleFor(x => x.Data)
                .NotEmpty()
                .WithMessage("A data do agendamento é obrigatória.")
                .Must(data => data >= DateOnly.FromDateTime(DateTime.Now))
                .WithMessage("A data do agendamento não pode ser anterior à data atual.");

            RuleFor(x => x.HorarioInicio)
                .NotNull()
                .WithMessage("O horário de início é obrigatório quando o agendamento não é para o dia todo.")
                .When(x => !x.DiaTodo);

            RuleFor(x => x.HorarioTermino)
                .NotNull()
                .WithMessage("O horário de término é obrigatório quando o agendamento não é para o dia todo.")
                .When(x => !x.DiaTodo);

            RuleFor(x => x)
                .Must(x => x.HorarioTermino > x.HorarioInicio)
                .WithMessage("O horário de término deve ser maior que o horário de início.");

            RuleFor(x => x.Status)
                .IsInEnum()
                .WithMessage("O status do agendamento desejado é inválido.");
        }
    }
}