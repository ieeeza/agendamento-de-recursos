using authAPI.FuncionarioFuncoes.DTOs;
using FluentValidation;

namespace authAPI.FuncionarioFuncoes.Validadores
{
    public class ValidarEntradasAtribuirFuncao : AbstractValidator<CriarFuncionarioFuncaoDto>
    {
        public ValidarEntradasAtribuirFuncao()
        {
            RuleFor(x => x.EmailFuncionario)
                .NotEmpty()
                .EmailAddress()
                .WithMessage("O email do funcionário é inválido.");

            RuleFor(x => x.FuncaoNome)
                .NotEmpty()
                .WithMessage("O nome da função é inválido.");

            RuleFor(x => x.CriadoPorFuncionarioEmail)
                .NotEmpty()
                .EmailAddress()
                .WithMessage("O email do funcionário que criou a função é inválido.");
        }
    }
}
