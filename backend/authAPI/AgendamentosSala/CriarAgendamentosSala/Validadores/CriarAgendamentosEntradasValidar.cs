using authAPI.AgendamentosSala.CriarAgendamentosSala.DTOs;
using FluentValidation;

namespace authAPI.AgendamentosSala.CriarAgendamentosSala.Validadores
{
    public class CriarAgendamentosEntradasValidar : AbstractValidator<AgendamentosSalaFuncao>
    {
        public CriarAgendamentosEntradasValidar()
        {
            RuleFor(x => x.SalaNome)
                .NotEmpty()
                .WithMessage("O nome da sala é obrigatório.");
            RuleFor(x => x.FuncionarioEmail)
                .NotEmpty()
                .WithMessage("O email do funcionário é obrigatório.");
            RuleFor(x => x.FuncaoNome)
                .NotEmpty()
                .WithMessage("O nome da função é obrigatório.");
            RuleFor(x => x.DataInicio)
                .LessThanOrEqualTo(x => x.DataFim)
                .WithMessage("A data de início deve ser menor ou igual à data de fim.");
            RuleFor(x => x.HorarioInicio)
                .LessThan(x => x.HorarioFim)
                .WithMessage("O horário de início deve ser menor que o horário de fim.");
            RuleFor(x => x.Descricao)
                .NotEmpty()
                .WithMessage("A descrição é obrigatória.");
            RuleFor(x => x.DatasAgendamento)
                .NotEmpty()
                .WithMessage("A lista de datas para agendamento não pode ser vazia.");
        }
    }
}
