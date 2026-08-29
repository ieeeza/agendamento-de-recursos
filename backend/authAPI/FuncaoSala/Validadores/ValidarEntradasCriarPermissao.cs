using authAPI.FuncaoSala.DTOs.request;
using authAPI.FuncaoSala.Enums;
using FluentValidation;

namespace authAPI.FuncaoSala.Validadores
{
    public class ValidarEntradasCriarPermissao : AbstractValidator<CriarPermissaoFuncionarioFuncaoDto>
    {
        public ValidarEntradasCriarPermissao()
        {
            RuleFor(x => x.FuncaoId)
                .GreaterThan(0)
                .WithMessage("O ID da função do funcionário deve ser maior que zero.");

            RuleFor(x => x.Escopo)
                .IsInEnum()
                .WithMessage("O escopo informado é inválido.");

            RuleFor(x => x)
                .Must(x => x.PodeVisualizar || x.PodeAgendar || x.PodeCancelar)
                .WithMessage("Informe pelo menos uma permissão: visualizar, agendar ou cancelar.");

            When(x => x.Escopo == EscopoSalaEnum.Especificas, () =>
            {
                RuleFor(x => x.SalaIds)
                    .NotNull()
                    .WithMessage("A lista de salas permitidas não pode ser nula.")
                    .Must(salas => salas.Count > 0)
                    .WithMessage("Quando o escopo for específico, informe pelo menos uma sala permitida.");
            });
        }
    }
}
