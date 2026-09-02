using authAPI.AgendamentosNotebooks;
using authAPI.AgendamentosNotebooks.CriarAgendamentosNotebooks;
using authAPI.AgendamentosNotebooksDesejado.DomainServices;
using authAPI.AgendamentosNotebooksDesejado.Interface;
using authAPI.Exceptions;
using authAPI.Funcionario.Interface;
using authAPI.Models;
using authAPI.Notebooks;
using authAPI.Notebooks.Interface;
using FluentValidation;
using authAPI.Security;
using authAPI.AgendamentosNotebooks.Interface;

namespace authAPI.AgendamentosNotebooksDesejado
{
    public class AgendamentosNotebooksDesejadoService(
        IAgendamentosNotebooksDesejadoRepositoryInterface agendamentosNotebooksDesejadoRepository,
        IFuncionarioRepositoryInterface funcionarioRepository,
        IValidator<AgendamentosNotebooksDesejadoModel> agendamentosNotebooksDesejadoValidador,
        CriarAgendamentoNotebooksDesejadoVerificacao criarAgendamentoNotebooksDesejadoVerificacao,
        INotebooksInterface notebooksService,
        IAgendamentosNotebooksRepository agendamentosNotebooksRepository,
        CurrentUserService currentUserService
    ) : IAgendamentosNotebooksDesejadoInterface
    {
        public async Task ChecaSeExisteAgendamentoDesejadoParaODia(DateOnly data)
        {
            List<AgendamentosNotebooksDesejadoModel> agendamentos = await agendamentosNotebooksDesejadoRepository.ChecaSeExisteAgendamentoDesejadoParaODia(data);

            if (agendamentos.Count <= 0)
                return;

            foreach (AgendamentosNotebooksDesejadoModel agendamento in agendamentos)
            {
                ServiceResponse<List<NotebooksModel>> notebooksDisponiveis =
                await notebooksService.BuscarDisponabilidadeDeAgendamentoDia(
                    agendamento.Data,
                    agendamento.HorarioInicio,
                    agendamento.HorarioTermino
                );

                if (!notebooksDisponiveis.Sucesso)
                    continue;

                bool notebookEstaDisponivel = notebooksDisponiveis.Dados != null &&
                    notebooksDisponiveis.Dados.Any(x => x.Patrimonio == agendamento.NotebookPatrimonio);

                if (!notebookEstaDisponivel)
                    continue;

                AgendamentosNotebooksModel agendamentoConvertido = new()
                {
                    NotebookPatrimonio = agendamento.NotebookPatrimonio,
                    FuncionarioName = agendamento.FuncionarioName,
                    Data = agendamento.Data,
                    Descricao = agendamento.Descricao,
                    HorarioInicio = agendamento.HorarioInicio,
                    HorarioTermino = agendamento.HorarioTermino,
                    DiaTodo = agendamento.DiaTodo,
                };

                await agendamentosNotebooksRepository.CriarAgendamentos([agendamentoConvertido]);
                await agendamentosNotebooksDesejadoRepository.DeletarAgendamentoNotebookDesejadoAsync(agendamento);
            }
        }

        public async Task<ServiceResponse<string>> CriarAgendamentosNotesbooksDesejadoAsync(List<AgendamentosNotebooksDesejadoModel> novosAgendamentos)
        {
            if (novosAgendamentos == null)
            {
                return new ServiceResponse<string>
                {
                    Dados = null,
                    Mensagem = "O agendamento de Notebook Desejado não pode ser nulo.",
                    Sucesso = false
                };
            }

            if (novosAgendamentos.Count > 100)
                throw new BadRequestException("É permitido criar no máximo 100 agendamentos por solicitação.");

            string currentUserEmail = (await currentUserService.GetRequiredUser()).Name;

            foreach (AgendamentosNotebooksDesejadoModel agendamento in novosAgendamentos)
            {
                agendamento.Id = 0;
                agendamento.FuncionarioName = currentUserEmail;
                agendamento.Ativo = true;

                FluentValidation.Results.ValidationResult resultado = await agendamentosNotebooksDesejadoValidador.ValidateAsync(agendamento);

                if (!resultado.IsValid)
                {
                    string erros = string.Join("; ", resultado.Errors.Select(e => e.ErrorMessage));
                    return new ServiceResponse<string>
                    {
                        Dados = null,
                        Mensagem = $"Validação falhou: {erros}",
                        Sucesso = false
                    };
                }

                await funcionarioRepository.ChecaSeUsuarioExistePorEmail(agendamento.FuncionarioName);
                await criarAgendamentoNotebooksDesejadoVerificacao.Verificar(agendamento);
                await agendamentosNotebooksDesejadoRepository.CriarAgendamentosNotesbooksDesejadoAsync(agendamento);
            }

            return new ServiceResponse<string>
            {
                Dados = null,
                Mensagem = "Agendamento de Notebook Desejado criado com sucesso.",
                Sucesso = true
            };
        }

        public async Task<ServiceResponse<string>> DeletarAgendamentoNotebookDesejadoAsync(int id)
        {
            AgendamentosNotebooksDesejadoModel agendamento = await agendamentosNotebooksDesejadoRepository.BuscaAgendamentoDesejadoPorId(id)
                ?? throw new BadRequestException("Agendamento desejado não encontrado.");

            await currentUserService.EnsureSelfOrAdmin(agendamento.FuncionarioName);

            await agendamentosNotebooksDesejadoRepository.DeletarAgendamentoNotebookDesejadoAsync(agendamento);

            return new ServiceResponse<string>
            {
                Dados = null,
                Mensagem = "Agendamento de notebook desejado deletado com sucesso.",
                Sucesso = true
            };
        }

        public async Task<ServiceResponse<List<AgendamentosNotebooksDesejadoModel>>> ObterAgendamentosNotebooksDesejadoAsync()
        {
            await currentUserService.EnsureAdmin();

            List<AgendamentosNotebooksDesejadoModel> AgendamentosNotebooksDesejados = await agendamentosNotebooksDesejadoRepository.ObterAgendamentosNotebooksDesejadoAsync();

            return new ServiceResponse<List<AgendamentosNotebooksDesejadoModel>>
            {
                Dados = AgendamentosNotebooksDesejados,
                Mensagem = "Agendamentos de Notebooks Desejado obtidos com sucesso.",
                Sucesso = true
            };
        }
    }
}
