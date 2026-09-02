using authAPI.AgendamentosDispositivosDiversos.Interface;
using authAPI.AgendamentosSala.Validadores;
using authAPI.Email;
using authAPI.Exceptions;
using authAPI.Models;
using authAPI.Security;

namespace authAPI.AgendamentosDispositivosDiversos
{
    public class AgendamentosDispositivosDiversosService(
        EmailService emailService,
        IAgendamentosDispositivosDiversosRepository agendamentosDispositivosDiversosRepository,
        CurrentUserService currentUserService
    ) : IAgendamentosDispositivosDiversosInterface
    {
        public async Task<ServiceResponse<List<AgendamentosDispositivosDiversosModel>>> BuscarAgendamentosDispositivosDiversosAtivosFuncionario(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                throw new BadRequestException("Informe um email ou ID para buscar os agendamentos.");

            List<AgendamentosDispositivosDiversosModel> agendamentos;

            if (int.TryParse(input, out int agendamentoID))
            {
                agendamentos = await agendamentosDispositivosDiversosRepository.BuscarAgendamentosDispositivosDiversosPorId(agendamentoID);
            }
            else if (ValidarEntradasUnicas.EmailValido(input))
            {
                agendamentos = await agendamentosDispositivosDiversosRepository.BuscarAgendamentosDispositivosDiversosPorEmailFuncionario(input);
            }
            else
            {
                throw new BadRequestException("O campo de busca deve ser um ID numérico ou um email válido.");
            }

            Funcionario.FuncionarioModel currentUser = await currentUserService.GetRequiredUser();
            if (!currentUser.IsAdmin && agendamentos.Any(x => !string.Equals(x.EmailFuncionario, currentUser.Name, StringComparison.OrdinalIgnoreCase)))
                throw new ForbiddenException("Acesso negado a agendamentos de outro funcionário.");

            return new ServiceResponse<List<AgendamentosDispositivosDiversosModel>>
            {
                Dados = agendamentos,
                Mensagem = agendamentos.Count > 0
                    ? "Busca concluída com sucesso!"
                    : "Nenhum agendamento encontrado!",
                Sucesso = true
            };
        }

        public async Task<ServiceResponse<List<AgendamentosDispositivosDiversosModel>>> BuscarAgendamentosDispositivosDiversosAtivosData(DateOnly data)
        {
            List<AgendamentosDispositivosDiversosModel> agendamentos =
                await agendamentosDispositivosDiversosRepository.BuscarAgendamentosDispositivosDiversosPorData(data);

            return new ServiceResponse<List<AgendamentosDispositivosDiversosModel>>
            {
                Dados = agendamentos,
                Mensagem = agendamentos.Count > 0
                    ? "Busca concluída com sucesso!"
                    : "Nenhum agendamento encontrado para a data selecionada!",
                Sucesso = true
            };
        }

        public async Task<ServiceResponse<string>> ApagarAgendamentoDispositivoDiverso(int id, string email)
        {
            Funcionario.FuncionarioModel currentUser = await currentUserService.GetRequiredUser();
            AgendamentosDispositivosDiversosModel? agendamento =
                await agendamentosDispositivosDiversosRepository.BuscarAgendamentoDispositivoDiversoPorIdEmail(id, currentUser.Name)
                ?? throw new NotFoundException("Agendamento não existe!");

            await agendamentosDispositivosDiversosRepository.ApagarAgendamento(agendamento);

            return new ServiceResponse<string>
            {
                Dados = null,
                Mensagem = "Agendamento apagado com sucesso!",
                Sucesso = true
            };
        }

        public async Task<ServiceResponse<string>> ApagarAgendamentoDispositivoDiversoAdministrador(int id, string email)
        {
            await currentUserService.EnsureAdmin();

            AgendamentosDispositivosDiversosModel agendamento =
                await agendamentosDispositivosDiversosRepository.BuscarAgendamentoDispositivoDiversoPorId(id)
                ?? throw new NotFoundException("Agendamento não existe!");

            await agendamentosDispositivosDiversosRepository.ApagarAgendamento(agendamento);

            return new ServiceResponse<string>
            {
                Dados = null,
                Mensagem = "Agendamento apagado com sucesso!",
                Sucesso = true
            };
        }

        public async Task ApagarAgendamentosDispositivosDiversosEntreDatas(DateOnly dataInicio, DateOnly dataFim)
        {
            List<AgendamentosDispositivosDiversosModel> agendamentos =
                await agendamentosDispositivosDiversosRepository.BuscarAgendamentosEntreDatas(dataInicio, dataFim);
            List<string> funcionariosEnviarEmail = [.. agendamentos.Select(a => a.EmailFuncionario).Distinct()];

            foreach (AgendamentosDispositivosDiversosModel agendamento in agendamentos)
            {
                await agendamentosDispositivosDiversosRepository.ApagarAgendamento(agendamento);
            }

            await emailService.EnviarEmail(
                funcionariosEnviarEmail,
                "Cancelamento de Agendamento",
                CriarCorpoEmail.GerarCorpoCancelamentoPorDataBloqueioDispositivosDiversos(agendamentos)
            );
        }
    }
}
