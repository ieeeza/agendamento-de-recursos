using FluentValidation;

namespace authAPI.AgendamentosSalaDesejado.Validadores
{
    public class ValidarEntradas : AbstractValidator<AgendamentosSalaDesejadoModel>
    {
        public ValidarEntradas()
        {
            RuleFor(x => x.Sala)
                .NotEmpty()
                .WithMessage("A sala é obrigatória.")
                .MaximumLength(100).WithMessage("A sala deve ter no máximo 100 caracteres.");
            RuleFor(x => x.Descricao)
                .NotEmpty()
                .WithMessage("A descrição é obrigatória.")
                .MaximumLength(150).WithMessage("A descrição deve ter no máximo 150 caracteres.");
            RuleFor(x => x.Data)
                .GreaterThanOrEqualTo(DateOnly.FromDateTime(DateTime.Now)).WithMessage("A data deve ser hoje ou no futuro.");
            RuleFor(x => x.Inicio)
                .LessThan(x => x.Fim).WithMessage("O horário de início deve ser antes do horário de fim.");
        }
    }
}
