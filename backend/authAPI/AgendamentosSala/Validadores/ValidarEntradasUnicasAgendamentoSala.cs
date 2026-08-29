using FluentValidation;

namespace authAPI.AgendamentosSala.Validadores
{
    public class ValidarEntradasUnicasAgendamentoSala : AbstractValidator<AgendamentosModel>
    {
        public ValidarEntradasUnicasAgendamentoSala()
        {
            const int tamanhoMinimoDescricao = 10;
            const int tamanhoMaximoDescricao = 500;

            TimeSpan horarioMinimo = new(6, 0, 0);
            TimeSpan horarioMaximo = new(23, 0, 0);

            RuleFor(x => x.SalaName)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("O nome da sala é obrigatório.")
                .MinimumLength(2)
                .WithMessage("O nome da sala deve ter pelo menos 2 caracteres.")
                .MaximumLength(100)
                .WithMessage("O nome da sala deve ter no máximo 100 caracteres.");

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

            RuleFor(x => x.HorarioInicio)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("O horário de início é obrigatório.")
                .Must(horario => horario >= horarioMinimo)
                .WithMessage($"O horário de início não pode ser antes de {horarioMinimo:hh\\:mm}.")
                .Must(horario => horario <= horarioMaximo)
                .WithMessage($"O horário de início não pode ser depois de {horarioMaximo:hh\\:mm}.");

            RuleFor(x => x.HorarioTermino)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("O horário de término é obrigatório.")
                .Must(horario => horario >= horarioMinimo)
                .WithMessage($"O horário de término não pode ser antes de {horarioMinimo:hh\\:mm}.")
                .Must(horario => horario <= horarioMaximo)
                .WithMessage($"O horário de término não pode ser depois de {horarioMaximo:hh\\:mm}.");

            RuleFor(x => x)
                .Must(x => x.HorarioInicio < x.HorarioTermino)
                .WithMessage("O horário de início deve ser menor que o horário de término.");

            RuleFor(x => x)
                .Must(x => x.HorarioTermino - x.HorarioInicio >= TimeSpan.FromMinutes(15))
                .WithMessage("O agendamento deve ter duração mínima de 15 minutos.");

            RuleFor(x => x)
                .Must(x => x.HorarioTermino - x.HorarioInicio <= TimeSpan.FromHours(12))
                .WithMessage("O agendamento não pode ter duração maior que 12 horas.");
        }
    }
}
