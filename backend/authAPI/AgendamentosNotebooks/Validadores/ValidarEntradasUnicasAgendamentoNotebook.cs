using FluentValidation;

namespace authAPI.AgendamentosNotebooks.Validadores
{
    public class ValidarEntradasUnicasAgendamentoNotebook : AbstractValidator<AgendamentosNotebooksModel>
    {
        public ValidarEntradasUnicasAgendamentoNotebook()
        {
            const int tamanhoMinimoDescricao = 10;
            const int tamanhoMaximoDescricao = 500;

            TimeSpan horarioMinimo = new(6, 0, 0);
            TimeSpan horarioMaximo = new(23, 0, 0);

            RuleFor(x => x.NotebookPatrimonio)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("O patrimônio do notebook é obrigatório.")
                .MinimumLength(2)
                .WithMessage("O patrimônio do notebook deve ter pelo menos 2 caracteres.")
                .MaximumLength(100)
                .WithMessage("O patrimônio do notebook deve ter no máximo 100 caracteres.");

            RuleFor(x => x.FuncionarioName)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("O e-mail do funcionário é obrigatório.")
                .MinimumLength(3)
                .WithMessage("O e-mail do funcionário deve ter pelo menos 3 caracteres.")
                .MaximumLength(150)
                .WithMessage("O e-mail do funcionário deve ter no máximo 150 caracteres.")
                .EmailAddress()
                .WithMessage("O e-mail do funcionário é inválido.");

            RuleFor(x => x.Data)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("A data do agendamento é obrigatória.")
                .Must(data => data != DateOnly.MinValue)
                .WithMessage("A data do agendamento é inválida.")
                .Must(data => data >= DateOnly.FromDateTime(DateTime.Now))
                .WithMessage("A data do agendamento não pode ser anterior à data atual.");

            RuleFor(x => x.Descricao)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("A descrição é obrigatória.")
                .MinimumLength(tamanhoMinimoDescricao)
                .WithMessage($"A descrição deve ter pelo menos {tamanhoMinimoDescricao} caracteres.")
                .MaximumLength(tamanhoMaximoDescricao)
                .WithMessage($"A descrição deve ter no máximo {tamanhoMaximoDescricao} caracteres.");

            When(x => x.DiaTodo, () =>
            {
                RuleFor(x => x.DataEntrega)
                    .Cascade(CascadeMode.Stop)
                    .NotNull()
                    .WithMessage("A data de entrega é obrigatória para agendamentos de vários dias.")
                    .Must(dataEntrega => dataEntrega == null || dataEntrega >= DateOnly.FromDateTime(DateTime.Now))
                    .WithMessage("A data de entrega não pode ser anterior à data atual.");

                RuleFor(x => x)
                    .Must(x => x.DataEntrega != null && x.Data < x.DataEntrega)
                    .WithMessage("A data de início deve ser anterior à data de entrega.");

                RuleFor(x => x.HorarioInicio)
                    .Null()
                    .WithMessage("Agendamentos de vários dias não devem informar horário de início.");

                RuleFor(x => x.HorarioTermino)
                    .Null()
                    .WithMessage("Agendamentos de vários dias não devem informar horário de término.");
            });

            When(x => !x.DiaTodo, () =>
            {
                RuleFor(x => x.DataEntrega)
                    .Null()
                    .WithMessage("A data de entrega só deve ser informada em agendamentos de vários dias.");

                RuleFor(x => x.HorarioInicio)
                    .NotNull()
                    .WithMessage("O horário de início é obrigatório.");

                RuleFor(x => x.HorarioTermino)
                    .NotNull()
                    .WithMessage("O horário de término é obrigatório.");

                RuleFor(x => x)
                    .Must(x => x.HorarioInicio >= horarioMinimo)
                    .When(x => x.HorarioInicio.HasValue)
                    .WithMessage($"O horário de início não pode ser antes de {horarioMinimo:hh\\:mm}.");

                RuleFor(x => x)
                    .Must(x => x.HorarioInicio <= horarioMaximo)
                    .When(x => x.HorarioInicio.HasValue)
                    .WithMessage($"O horário de início não pode ser depois de {horarioMaximo:hh\\:mm}.");

                RuleFor(x => x)
                    .Must(x => x.HorarioTermino >= horarioMinimo)
                    .When(x => x.HorarioTermino.HasValue)
                    .WithMessage($"O horário de término não pode ser antes de {horarioMinimo:hh\\:mm}.");

                RuleFor(x => x)
                    .Must(x => x.HorarioTermino <= horarioMaximo)
                    .When(x => x.HorarioTermino.HasValue)
                    .WithMessage($"O horário de término não pode ser depois de {horarioMaximo:hh\\:mm}.");

                RuleFor(x => x)
                    .Must(x => x.HorarioInicio < x.HorarioTermino)
                    .When(x => x.HorarioInicio.HasValue && x.HorarioTermino.HasValue)
                    .WithMessage("O horário de início deve ser menor que o horário de término.");

                RuleFor(x => x)
                    .Must(x => x.HorarioTermino - x.HorarioInicio >= TimeSpan.FromMinutes(15))
                    .When(x => x.HorarioInicio.HasValue && x.HorarioTermino.HasValue)
                    .WithMessage("O agendamento deve ter duração mínima de 15 minutos.");

                RuleFor(x => x)
                    .Must(x => x.HorarioTermino - x.HorarioInicio <= TimeSpan.FromHours(12))
                    .When(x => x.HorarioInicio.HasValue && x.HorarioTermino.HasValue)
                    .WithMessage("O agendamento não pode ter duração maior que 12 horas.");
            });
        }
    }
}
