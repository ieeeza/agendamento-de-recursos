using authAPI.DispositivosDiversos.Dtos.request;
using FluentValidation;

namespace authAPI.DispositivosDiversos.Validations
{
    public class UpdateDispositivosDiversosValidation : AbstractValidator<UpdateDispositivosDiversosRequestDto>
    {
        public UpdateDispositivosDiversosValidation()
        {
            RuleFor(x => x.Patrimonio)
                .NotEmpty().WithMessage("O patrimônio é obrigatório.")
                .MaximumLength(50).WithMessage("O patrimônio não pode exceder 50 caracteres.");
            RuleFor(x => x.Nome)
                .NotEmpty().WithMessage("O nome é obrigatório.")
                .MaximumLength(100).WithMessage("O nome não pode exceder 100 caracteres.");
            RuleFor(x => x.Tipo)
                .NotEmpty().WithMessage("O tipo é obrigatório.")
                .MaximumLength(100).WithMessage("O tipo não pode exceder 100 caracteres.");
            RuleFor(x => x.Descricao)
                .NotEmpty().WithMessage("A descrição é obrigatória.")
                .MaximumLength(500).WithMessage("A descrição não pode exceder 500 caracteres.");
        }
    }
}
