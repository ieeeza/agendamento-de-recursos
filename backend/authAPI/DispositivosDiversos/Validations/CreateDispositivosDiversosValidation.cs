using authAPI.DispositivosDiversos.Dtos.request;
using FluentValidation;

namespace authAPI.DispositivosDiversos.Validations
{
    public class CreateDispositivosDiversosValidation : AbstractValidator<CreateDispositivoDiversoRequestDto>
    {
        public CreateDispositivosDiversosValidation()
        {
            RuleFor(x => x.Patrimonio)
                .NotEmpty().WithMessage("O campo 'Patrimônio' é obrigatório.")
                .MaximumLength(50).WithMessage("O campo 'Patrimônio' deve ter no máximo 50 caracteres.");
            RuleFor(x => x.Nome)
                .NotEmpty().WithMessage("O campo 'Nome' é obrigatório.")
                .MaximumLength(100).WithMessage("O campo 'Nome' deve ter no máximo 100 caracteres.");
            RuleFor(x => x.Tipo)
                .NotEmpty().WithMessage("O campo 'Tipo' é obrigatório.")
                .MaximumLength(100).WithMessage("O campo 'Tipo' deve ter no máximo 100 caracteres.");
            RuleFor(x => x.Descricao)
                .NotEmpty().WithMessage("O campo 'Descrição' é obrigatório.")
                .MaximumLength(500).WithMessage("O campo 'Descrição' deve ter no máximo 500 caracteres.");
        }
    }
}
