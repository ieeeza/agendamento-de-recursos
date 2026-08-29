using authAPI.AgendamentosNotebooks.Interface;
using authAPI.AgendamentosNotebooks.Validadores;
using authAPI.DiasBloqueados.Interface;
using authAPI.Email;
using authAPI.Exceptions;
using authAPI.Models;

namespace authAPI.AgendamentosNotebooks.CriarAgendamentosNotebooks
{
    public class CriarAgendamentosNotebooksService(
        AgendamentoNotebookValidador agendamentoNotebookValidador,
        IDiasBloqueadosRepository diasBloqueadosRepository,
        EmailService emailService,
        IAgendamentosNotebooksRepository agendamentosNotebooksRepository
        ) : ICriarAgendamentosNotebooksInterface
    {
        private readonly DateOnly today = DateOnly.FromDateTime(DateTime.Now);

        public async Task<ServiceResponse<List<AgendamentosNotebooksModel>>> CriarAgendamentosNotebooks(List<AgendamentosNotebooksModel> novosAgendamentos)
        {
            if (novosAgendamentos == null || novosAgendamentos.Count == 0)
                throw new BadRequestException("Nenhum agendamento fornecido. Por favor, envie pelo menos um agendamento para criar.");

            await agendamentoNotebookValidador.ValidarNovosAgendamentosNotebooks(novosAgendamentos);

            List<AgendamentosNotebooksModel> agendamentosHoje = [];
            List<AgendamentosNotebooksModel> agendamentosValidados = [];
            List<AgendamentosNotebooksModel> notebooksAgendadoHorario = [];
            List<AgendamentosNotebooksModel> notebooksAgendadosData = [];

            foreach (AgendamentosNotebooksModel novoAgendamento in novosAgendamentos)
            {
                if (await diasBloqueadosRepository.VerificarSeDataSobrepoe(novoAgendamento.Data))
                {
                    return new ServiceResponse<List<AgendamentosNotebooksModel>>
                    {
                        Dados = null,
                        Mensagem = $"A data {novoAgendamento.Data:dd/MM/yyyy} é um dia bloqueado. Por favor, escolha outra data.",
                        Sucesso = false
                    };
                }

                agendamentosValidados.Add(novoAgendamento);
                if (novoAgendamento.Data == today) agendamentosHoje.Add(novoAgendamento);
                if (novoAgendamento.Data == today && novoAgendamento.DataEntrega == null) notebooksAgendadoHorario.Add(novoAgendamento);
                if (novoAgendamento.Data == today && novoAgendamento.DataEntrega != null) notebooksAgendadosData.Add(novoAgendamento);
            }

            await agendamentosNotebooksRepository.CriarAgendamentos(agendamentosValidados);

            if (notebooksAgendadoHorario.Count > 0)
                await emailService.EnviarEmail(
                    [novosAgendamentos[0].FuncionarioName],
                    "Confirmação de agendamento de notebooks",
                    CriarCorpoEmail.GerarCorpoConfirmacaoDeAgendamentoNotebooksDia(notebooksAgendadoHorario, novosAgendamentos[0].Data)
                );

            if (notebooksAgendadosData.Count > 0)
                await emailService.EnviarEmail(
                    [novosAgendamentos[0].FuncionarioName],
                    "Confirmação de agendamento de notebooks",
                    CriarCorpoEmail.GerarCorpoConfirmacaoDeAgendamentoNotebooksData(notebooksAgendadosData, novosAgendamentos[0].Data)
                );

            if (agendamentosHoje.Count > 0)
                await emailService.EnviarRelatorioAgendamentosNotebookAdministradores();


            return new ServiceResponse<List<AgendamentosNotebooksModel>>
            {
                Mensagem = "Agendamentos salvos com sucesso.",
                Sucesso = true,
            };
        }
    }
}
