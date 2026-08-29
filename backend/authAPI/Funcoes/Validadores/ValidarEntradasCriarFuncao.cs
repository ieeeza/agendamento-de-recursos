using FluentValidation;

namespace authAPI.Funcoes.Validadores
{
    public class ValidarEntradasCriarFuncao : AbstractValidator<FuncoesModel>
    {
        public ValidarEntradasCriarFuncao()
        {
            RuleFor(x => x.Nome)
                .NotEmpty()
                .WithMessage("O nome da função é obrigatório.")
                .MaximumLength(25).WithMessage("O nome da função deve ter no máximo 25 caracteres.");

            RuleFor(x => x.Descricao)
                .NotEmpty()
                .WithMessage("A descrição da função é obrigatória.")
                .MaximumLength(200).WithMessage("A descrição da função deve ter no máximo 200 caracteres.");
        }
    }
}
