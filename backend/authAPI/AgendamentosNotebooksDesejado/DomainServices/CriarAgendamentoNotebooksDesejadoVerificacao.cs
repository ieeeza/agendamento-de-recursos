using authAPI.AgendamentosNotebooksDesejado.Interface;
using authAPI.Exceptions;
using authAPI.Models;
using authAPI.Notebooks;
using authAPI.Notebooks.Interface;

namespace authAPI.AgendamentosNotebooksDesejado.DomainServices
{
    public class CriarAgendamentoNotebooksDesejadoVerificacao(
        INotebooksRepository notebooksRepository,
        IAgendamentosNotebooksDesejadoRepositoryInterface agendamentosNotebooksRepository,
        INotebooksInterface notebooksService
        )
    {
        public async Task Verificar(AgendamentosNotebooksDesejadoModel agendamento)
        {
            List<NotebooksModel> notebooks = await notebooksRepository.BuscarTodosOsNotebooks();

            ServiceResponse<List<NotebooksModel>> notebooksDisponiveis =
                await notebooksService.BuscarDisponabilidadeDeAgendamentoDia(
                    agendamento.Data,
                    agendamento.HorarioInicio,
                    agendamento.HorarioTermino
                );

            if (!notebooksDisponiveis.Sucesso)
                throw new BadRequestException(notebooksDisponiveis.Mensagem);

            bool notebookEstaDisponivel = notebooksDisponiveis.Dados != null &&
                notebooksDisponiveis.Dados.Any(x => x.Patrimonio == agendamento.NotebookPatrimonio);

            if (notebookEstaDisponivel)
                throw new BadRequestException(
                    "O notebook está disponível para o horário indicado. Por favor, faça o agendamento normalmente."
                );

            if (!notebooks.Any(n => n.Patrimonio == agendamento.NotebookPatrimonio))
                throw new BadRequestException("Notebook informado não existe!");

            if (await agendamentosNotebooksRepository.VerificaSeJaExisteAgendamentoDesejadoParaFuncionarioDia(agendamento))
                throw new BadRequestException("Já existe um agendamento desejado para este funcionário neste dia!");


        }
    }
}
