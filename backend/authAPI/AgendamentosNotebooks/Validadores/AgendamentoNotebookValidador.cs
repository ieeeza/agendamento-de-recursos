using authAPI.AgendamentosNotebooks.Interface;
using authAPI.Exceptions;
using authAPI.Funcionario.Interface;
using authAPI.Notebooks.Interface;
using FluentValidation;

namespace authAPI.AgendamentosNotebooks.Validadores
{
    public class AgendamentoNotebookValidador
        (
            IFuncionarioRepositoryInterface funcionarioRepository,
            INotebooksRepository notebooksRepository,
            IAgendamentosNotebooksRepository agendamentosNotebooksRepository,
            IValidator<AgendamentosNotebooksModel> validarEntradasAgendamentoNotebook
        )
    {
        public async Task ValidarNovosAgendamentosNotebooks(List<AgendamentosNotebooksModel> agendamentos)
        {
            if (!await funcionarioRepository.ChecaSeFuncionarioExisteAtivo(agendamentos[0].FuncionarioName))
                throw new NotFoundException("Funcionário não encontrado");

            foreach (AgendamentosNotebooksModel agendamento in agendamentos)
            {
                FluentValidation.Results.ValidationResult resultado = await validarEntradasAgendamentoNotebook.ValidateAsync(agendamento);

                if (!resultado.IsValid)
                    throw new BadRequestException($"Entradas inválidas para o agendamento: {string.Join("; ", resultado.Errors.Select(e => e.ErrorMessage))}");

                if (!await notebooksRepository.ChecaSeNotebookExiste(agendamento.NotebookPatrimonio))
                    throw new NotFoundException($"Notebook com patrimônio {agendamento.NotebookPatrimonio} não encontrado");

                if (await agendamentosNotebooksRepository.AgendamentoExiste(agendamento))
                    throw new BadRequestException("Já existe um agendamento para esse notebook nesse horário");
            }
        }
    }
}
