using authAPI.AgendamentosNotebooks.Interface;
using authAPI.AgendamentosNotebooksDesejado.Interface;
using authAPI.AgendamentosSala.Validadores;
using authAPI.Dtos;
using authAPI.Email;
using authAPI.Exceptions;
using authAPI.Models;
using Microsoft.AspNetCore.Mvc;
using authAPI.Security;

namespace authAPI.AgendamentosNotebooks
{
    public class AgendamentosNotebooksService
        (
            EmailService emailService,
            IAgendamentosNotebooksRepository agendamentosNotebooksRepository,
            IAgendamentosNotebooksDesejadoInterface agendamentosNotebooksDesejadoService,
            CurrentUserService currentUserService
        ) : IAgendamentosNotebooksInterface
    {
        static readonly TimeOnly meioDia = new(12, 0);

        public async Task<ServiceResponse<List<AgendamentosNotebooksModel>>> BuscarAgendamentosNotebooksAtivosFuncionario(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                throw new BadRequestException("Informe um email ou ID para buscar os agendamentos.");

            List<AgendamentosNotebooksModel> agendamentos;

            if (int.TryParse(input, out int agendamentoID))
            {
                agendamentos = await agendamentosNotebooksRepository.BuscarAgendamentosNotebooksPorId(agendamentoID);
            }
            else if (ValidarEntradasUnicas.EmailValido(input))
            {
                agendamentos = await agendamentosNotebooksRepository.BuscarNotebooksAgendamentsPorEmailFuncionario(input);
            }
            else
            {
                throw new BadRequestException("O campo de busca deve ser um ID numérico ou um email válido.");
            }

            Funcionario.FuncionarioModel currentUser = await currentUserService.GetRequiredUser();
            if (!currentUser.IsAdmin && agendamentos.Any(x => !string.Equals(x.FuncionarioName, currentUser.Name, StringComparison.OrdinalIgnoreCase)))
                throw new ForbiddenException("Acesso negado a agendamentos de outro funcionário.");

            return new ServiceResponse<List<AgendamentosNotebooksModel>>
            {
                Dados = agendamentos,
                Mensagem = agendamentos.Count > 0
                    ? "Busca concluída com sucesso!"
                    : "Nenhum agendamento encontrado!",
                Sucesso = true
            };

        }
        public async Task<ServiceResponse<List<AgendamentosNotebooksModel>>> BuscarAgendamentosNotebookAtivosData(DateOnly data)
        {
            List<AgendamentosNotebooksModel> agendamentos = await agendamentosNotebooksRepository.BuscarAgendamentoNotebooksPorData(data);

            return new ServiceResponse<List<AgendamentosNotebooksModel>>
            {
                Dados = agendamentos,
                Mensagem = agendamentos.Count > 0
                    ? "Busca concluída com sucesso!"
                    : "Nenhum agendamento encontrado para a data selecionada!",
                Sucesso = agendamentos.Count > 0
            };
        }
        public async Task<ServiceResponse<List<AgendamentosNotebooksModel>>> BuscarAgendamentosNotebooksAtivosDataTempo([FromBody] NotebooksAgendamentosDados NotebooksAgendamentosDados)
        {
            DateOnly today = DateOnly.FromDateTime(DateTime.Now);
            TimeOnly horarioAgora = TimeOnly.FromDateTime(DateTime.Now);

            List<AgendamentosNotebooksModel> agendamentos = await agendamentosNotebooksRepository.BuscarAgendamentoNotebooksPorData(NotebooksAgendamentosDados.Data);
            List<AgendamentosNotebooksModel> agendamentosConflitantes =
            [.. agendamentos
                .Where(a =>
                    (
                        (NotebooksAgendamentosDados.Inicio >= a.HorarioInicio && NotebooksAgendamentosDados.Inicio < a.HorarioTermino) ||
                        (NotebooksAgendamentosDados.Fim > a.HorarioInicio && NotebooksAgendamentosDados.Fim <= a.HorarioTermino) ||
                        (NotebooksAgendamentosDados.Inicio <= a.HorarioInicio && NotebooksAgendamentosDados.Fim >= a.HorarioTermino)
                    )
                    && (a.DataEntrega == null || (a.DataEntrega > NotebooksAgendamentosDados.Data) || (NotebooksAgendamentosDados.Data == today && horarioAgora > meioDia))
                )
            ];

            List<AgendamentosNotebooksModel> agendamentosDisponiveis = [.. agendamentos.Except(agendamentosConflitantes)];

            return new ServiceResponse<List<AgendamentosNotebooksModel>>
            {
                Dados = agendamentosDisponiveis,
                Mensagem = agendamentosDisponiveis.Count > 0
                    ? "Busca concluída com sucesso!"
                    : "Nenhum agendamento disponível encontrado para o período selecionado!",
                Sucesso = true,
            };
        }
        public async Task<ServiceResponse<string>> ApagarAgendamentoNotebook(int id, string email)
        {
            Funcionario.FuncionarioModel currentUser = await currentUserService.GetRequiredUser();
            AgendamentosNotebooksModel? agendamento = await agendamentosNotebooksRepository.BuscarAgendamentoNotebooksPorIdEmail(id, currentUser.Name)
                ?? throw new NotFoundException("Agendamento não existe!");

            await agendamentosNotebooksRepository.ApagarAgendamento(agendamento);

            await agendamentosNotebooksDesejadoService.ChecaSeExisteAgendamentoDesejadoParaODia(agendamento.Data);

            return new ServiceResponse<string>
            {
                Dados = null,
                Mensagem = "Agendamento apagado com sucesso!",
                Sucesso = true
            };
        }
        public async Task<ServiceResponse<string>> ApagarAgendamentoNotebookAdministrador(int id, string email)
        {
            await currentUserService.EnsureAdmin();

            AgendamentosNotebooksModel agendamento = await agendamentosNotebooksRepository.BuscarAgendamentoNotebooksPorId(id)
                ?? throw new NotFoundException("Agendamento não existe!");

            await agendamentosNotebooksRepository.ApagarAgendamento(agendamento);

            await agendamentosNotebooksDesejadoService.ChecaSeExisteAgendamentoDesejadoParaODia(agendamento.Data);

            return new ServiceResponse<string>
            {
                Dados = null,
                Mensagem = "Agendamento apagado com sucesso!",
                Sucesso = true
            };
        }
        public async Task ApagarAgendamentosNotebooksEntreDatas(DateOnly dataInicio, DateOnly dataFim)
        {
            List<AgendamentosNotebooksModel> agendamentos = await agendamentosNotebooksRepository.BuscarAgendamentosEntreDatas(dataInicio, dataFim);
            List<string> funcionariosEnviarEmail = [.. agendamentos.Select(a => a.FuncionarioName).Distinct()];

            foreach (AgendamentosNotebooksModel agendamento in agendamentos)
            {
                await agendamentosNotebooksRepository.ApagarAgendamento(agendamento);
            }

            await emailService.EnviarEmail(
                funcionariosEnviarEmail,
                "Cancelamento de Agendamento",
                CriarCorpoEmail.GerarCorpoCancelamentoPorDataBloqueioNotebook(agendamentos)
            );
        }
    }
}
