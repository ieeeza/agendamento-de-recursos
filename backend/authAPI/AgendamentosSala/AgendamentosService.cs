using authAPI.AgendamentosSala.Interface;
using authAPI.AgendamentosSala.Validadores;
using authAPI.AgendamentosSalaDesejado.Interface;
using authAPI.DiasBloqueados;
using authAPI.DiasBloqueados.Interface;
using authAPI.Email;
using authAPI.Exceptions;
using authAPI.Funcionario.Interface;
using authAPI.FuncionarioFuncoes.Interface;
using authAPI.Models;
using FluentValidation;

namespace authAPI.AgendamentosSala
{
    public class AgendamentosService
        (
            EmailService emailService,
            IAgendamentosRepository agendamentosRepository,
            IFuncionarioRepositoryInterface funcionarioRepository,
            IDiasBloqueadosRepository diasBloqueadosRepository,
            IFuncionarioFuncoesRepositoryInterface funcionarioFuncoesRepository,
            IAgendamentosSalaDesejadoInterface agendamentosSalaDesejadoService,
            IValidator<AgendamentosModel> validarEntradasAgendamentos,
            IConfiguration configuration
        ) : IAgendamentosInterface
    {
        public async Task<ServiceResponse<List<AgendamentosModel>>> BuscarAgendamentosAtivosPorSalaData(string sala, DateOnly data)
        {
            DiasBloqueadosModel? diaBloqueado = await diasBloqueadosRepository.BuscarDiaBloqueadoPorData(data);

            if (diaBloqueado != null)
            {
                return new ServiceResponse<List<AgendamentosModel>>
                {
                    Dados = [],
                    Mensagem = $"Data bloqueada para agendamentos. Motivo: {diaBloqueado.Motivo}",
                    Sucesso = false
                };
            }

            List<AgendamentosModel> agendamentos = await agendamentosRepository.BuscarAgendamentosAtivosPorSala(sala, data);

            return new ServiceResponse<List<AgendamentosModel>>
            {
                Dados = agendamentos,
                Mensagem = (agendamentos.Count > 0
                    ? "Busca concluída com sucesso!"
                    : "Nenhum agendamento encontrado para o dia especificado!"),
                Sucesso = true
            };
        }
        public async Task<ServiceResponse<List<AgendamentosModel>>> BuscarAgendamentosAtivosPorFuncionario(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                throw new BadRequestException("O campo de busca não pode ser vazio.");

            List<AgendamentosModel> agendamentos;

            if (int.TryParse(input, out int agendamentoID))
            {
                agendamentos = await agendamentosRepository.BuscarAgendamentosAtivosPorID(agendamentoID);
            }
            else if (ValidarEntradasUnicas.EmailValido(input))
            {
                agendamentos = await agendamentosRepository.BuscarAgendamentosAtivosPorEmailFuncionario(input);
            }
            else
            {
                throw new BadRequestException("O campo de busca deve ser um ID numérico ou um email válido.");
            }

            return new ServiceResponse<List<AgendamentosModel>>
            {
                Dados = agendamentos,
                Mensagem = agendamentos.Count > 0
                    ? "Busca concluída com sucesso!"
                    : "Nenhum agendamento de sala encontrado!",
                Sucesso = true
            };
        }
        public async Task<ServiceResponse<string>> ApagarAgendamentoSala(int id, string email)
        {
            AgendamentosModel? agendamento = await agendamentosRepository.BuscarAgendamentoAtivoPorIdEmail(id, email)
                ?? throw new NotFoundException("Agendamento não existe");

            await agendamentosRepository.ApagarAgendamento(agendamento);

            await agendamentosSalaDesejadoService.ChecaSeSalaTemAGendamentoParaSerFeito(agendamento.SalaName);

            string monitoredRoomName = configuration["Application:Reporting:LabRoomName"] ?? "IT Lab";
            string monitoredRoleName = configuration["Application:Reporting:LabRoleName"] ?? "IT Lab";

            if (agendamento.SalaName == monitoredRoomName)
            {
                List<string> funcionariosNotificar = await funcionarioFuncoesRepository.BuscarEmailFuncionariosPelaFuncao(monitoredRoleName);

                await emailService.EnviarEmail(funcionariosNotificar,
                    $"Cancelamento de agendamento - {monitoredRoomName}",
                    CriarCorpoEmail.GerarCorpoCancelamentoAgendamento(
                        agendamento.FuncionarioName,
                        agendamento.SalaName,
                        agendamento.Data,
                        agendamento.HorarioInicio,
                        agendamento.HorarioTermino
                    )
                );
            }

            return new ServiceResponse<string>
            {
                Dados = null,
                Mensagem = "Agendamento deletado com sucesso",
                Sucesso = true
            };
        }
        public async Task<ServiceResponse<string>> ApagarAgendamentoSalaAdministrador(int id, string admin)
        {
            await funcionarioRepository.ChecaSeUsuarioAdministrador(admin);

            AgendamentosModel? agendamento = await agendamentosRepository.BuscaAgendamentoAtivoPorID(id)
                ?? throw new NotFoundException("Agendamento não existe");

            await agendamentosRepository.ApagarAgendamento(agendamento);

            await agendamentosSalaDesejadoService.ChecaSeSalaTemAGendamentoParaSerFeito(agendamento.SalaName);

            return new ServiceResponse<string>
            {
                Dados = null,
                Mensagem = "Agendamento deletado com sucesso",
                Sucesso = true
            };
        }
        public async Task ApagarAgendamentosSalaEntreDatas(DateOnly dataInicio, DateOnly dataFim)
        {
            List<AgendamentosModel> agendamentos = await agendamentosRepository.BuscarAgendamentosEntreDatas(dataInicio, dataFim);
            List<string> funcionariosParaNotificar = [.. agendamentos.Select(a => a.FuncionarioName).Distinct()];

            if (agendamentos.Count != 0)
            {
                foreach (AgendamentosModel agendamento in agendamentos)
                {
                    await agendamentosRepository.ApagarAgendamento(agendamento);
                }
            }

            await emailService.EnviarEmail([.. funcionariosParaNotificar],
                "Cancelamento de Agendamento",
                CriarCorpoEmail.GerarCorpoCancelamentoPorDataBloqueioSala(agendamentos)
            );
        }
        public async Task ApagarAgendamentosSalaEspecificaEntreDatas(string sala, DateOnly dataInicio, DateOnly dataFim)
        {
            List<AgendamentosModel> agendamentos = await agendamentosRepository.BuscarAgendamentosSalaEspecificaEntreDatas(sala, dataInicio, dataFim);
            List<string> funcionariosParaNotificar = [.. agendamentos.Select(a => a.FuncionarioName).Distinct()];

            if (agendamentos.Count != 0)
            {
                foreach (AgendamentosModel agendamento in agendamentos)
                {
                    await agendamentosRepository.ApagarAgendamento(agendamento);
                }
            }

            await emailService.EnviarEmail([.. funcionariosParaNotificar],
            "Cancelamento de Agendamento",
            CriarCorpoEmail.GerarCorpoCancelamentoPorDataBloqueioSala(agendamentos));
        }
        public async Task<ServiceResponse<string>> ApagarListaAgendamentosSala(string emailFuncionario, List<AgendamentosModel> agendamentos)
        {
            if (agendamentos == null || agendamentos.Count == 0)
                throw new BadRequestException("A lista de agendamentos não pode ser vazia.");

            if (!ValidarEntradasUnicas.EmailValido(emailFuncionario))
                throw new BadRequestException("Email do funcionário é inválido.");

            foreach (AgendamentosModel agendamento in agendamentos)
            {
                FluentValidation.Results.ValidationResult result = await validarEntradasAgendamentos.ValidateAsync(agendamento);

                if (!result.IsValid)
                    throw new BadRequestException($"Entradas inválidas para o agendamento: {string.Join("; ", result.Errors.Select(e => e.ErrorMessage))}");

                await agendamentosRepository.ApagarAgendamento(agendamento);
                
                await emailService.EnviarEmail([agendamento.FuncionarioName],
                "Cancelamento de Agendamento",
                CriarCorpoEmail.GerarCorpoCancelamentoAgendamentoSalaFuncionario(
                    agendamento,
                    emailFuncionario,
                    agendamento.FuncionarioName
                    )
                );
            }

            return new ServiceResponse<string>
            {
                Dados = null,
                Mensagem = "Agendamentos deletados com sucesso, os funcionários foram notificados",
                Sucesso = true
            };
        }
    }
}
