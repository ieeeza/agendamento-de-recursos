using authAPI.AgendamentosSala.CriarAgendamentosSala.DomainService;
using authAPI.AgendamentosSala.CriarAgendamentosSala.DTOs;
using authAPI.AgendamentosSala.CriarAgendamentosSala.DTOs.response;
using authAPI.AgendamentosSala.CriarAgendamentosSala.wrappers;
using authAPI.AgendamentosSala.Helpers;
using authAPI.DiasBloqueados;
using authAPI.Dtos.response;
using authAPI.Email;
using authAPI.Exceptions;
using authAPI.Models;
using FluentValidation;

namespace authAPI.AgendamentosSala.CriarAgendamentosSala
{
    public class CriarAgendamentoService(
        CriarAgendamentoServiceWrapper criarAgendamentoServiceWrapper,
        VerificarCriarAgendamentoFuncao verificarCriarAgendamentoFuncao,
        IValidator<AgendamentosModel> validarEntradasAgendamentos
    ) : ICriarAgendamentoSalaInterface
    {
        private readonly VerificarEnvioEmailDia verificarEnvioEmailDia = new(
            criarAgendamentoServiceWrapper.EmailService,
            criarAgendamentoServiceWrapper.Configuration
        );

        public async Task<ServiceResponse<AgendamentosCriarFuncaoResponse>> CriarAgendamentoSalaFuncao(AgendamentosSalaFuncao agendamentos)
        {
            List<AgendamentosModel> Criados = [];
            List<AgendamentosModel> agendamentosComErro = [];
            List<AgendamentosModel> agendamentosComConflitoDeHorario = [];

            if (agendamentos == null)
                throw new BadRequestException("Dados de entrada inválidos: O objeto de agendamento não pode ser nulo.");

            FluentValidation.Results.ValidationResult result = await criarAgendamentoServiceWrapper.ValidarCriarAgendamentoSalaFuncaoValidator.ValidateAsync(agendamentos);

            if (!result.IsValid)
                throw new BadRequestException($"Dados de entrada inválidos: {string.Join("; ", result.Errors.Select(e => e.ErrorMessage))}");

            await verificarCriarAgendamentoFuncao.Verificar(agendamentos);

            foreach (DateOnly data in agendamentos.DatasAgendamento)
            {
                AgendamentosModel novoAgendamento = new()
                {
                    SalaName = agendamentos.SalaNome,
                    FuncionarioName = agendamentos.FuncionarioEmail,
                    Data = data,
                    Descricao = agendamentos.Descricao,
                    HorarioInicio = agendamentos.HorarioInicio.ToTimeSpan(),
                    HorarioTermino = agendamentos.HorarioFim.ToTimeSpan(),
                    Som = false,
                    Ativo = true
                };

                DiasBloqueadosModel? diaBloqueado = await criarAgendamentoServiceWrapper.DiasBloqueadosRepository.BuscarDiaBloqueadoPorDataESalaAgendamentoSala(novoAgendamento.Data, novoAgendamento.SalaName);

                if (diaBloqueado != null)
                {
                    agendamentosComErro.Add(novoAgendamento);
                    continue;
                }

                if (await criarAgendamentoServiceWrapper.AgendamentosRepository.ChecaSeExisteConflito(novoAgendamento))
                {
                    List<AgendamentosModel> agendamentoComConflito = await criarAgendamentoServiceWrapper.AgendamentosRepository.BuscaAgendamentosConflitante(novoAgendamento);
                    agendamentosComConflitoDeHorario.AddRange(agendamentoComConflito);
                    continue;
                }

                await criarAgendamentoServiceWrapper.AgendamentosRepository.CriarAgendamento(novoAgendamento);
                Criados.Add(novoAgendamento);
            }

            return new ServiceResponse<AgendamentosCriarFuncaoResponse>
            {
                Dados = new AgendamentosCriarFuncaoResponse
                {
                    Criados = Criados,
                    Conflitados = agendamentosComErro,
                    ConflitosDeHorarios = agendamentosComConflitoDeHorario
                },
                Mensagem = agendamentosComErro.Count > 0
                    ? $"Alguns agendamentos não puderam ser criados devido a conflitos de horário."
                    : "Todos os agendamentos foram criados com sucesso.",
                Sucesso = true
            };
        }

        public async Task<ServiceResponse<ResultadoAgendamentoResposta>> CriarAgendamentosSala(List<AgendamentosModel> novosAgendamentos)
        {
            List<AgendamentosModel> agendamentosComErro = [];
            List<AgendamentosModel> agendamentosCriados = [];
            List<string> Erros = [];
            DateOnly hoje = DateOnly.FromDateTime(DateTime.Now);

            if (novosAgendamentos == null || novosAgendamentos.Count == 0)
                throw new BadRequestException("A lista de agendamentos não pode ser vazia.");

            foreach (AgendamentosModel agendamento in novosAgendamentos)
            {
                DiasBloqueadosModel? diaBloqueado = await criarAgendamentoServiceWrapper.DiasBloqueadosRepository.BuscarDiaBloqueadoPorDataESalaAgendamentoSala(agendamento.Data, agendamento.SalaName);

                FluentValidation.Results.ValidationResult result = await validarEntradasAgendamentos.ValidateAsync(agendamento);

                if (!result.IsValid)
                    throw new BadRequestException($"Entradas inválidas para o agendamento: {string.Join("; ", result.Errors.Select(e => e.ErrorMessage))}");

                if (diaBloqueado != null)
                {
                    Erros.Add($"Sala {agendamento.SalaName} bloqueada na data {agendamento.Data}. Motivo: {diaBloqueado.Motivo}");
                    agendamentosComErro.Add(agendamento);
                    continue;
                }

                if (!await criarAgendamentoServiceWrapper.SalaRepository.ChecaSeSalaExiste(agendamento.SalaName) ||
                    !await criarAgendamentoServiceWrapper.FuncionarioRepository.ChecaSeFuncionarioExisteAtivo(agendamento.FuncionarioName))
                {
                    Erros.Add("Sala ou funcionário não existe ou está inativo.");
                    agendamentosComErro.Add(agendamento);
                    continue;
                }

                if (agendamento.Data < hoje)
                {
                    Erros.Add("Não é permitido criar agendamento para datas passadas.");
                    agendamentosComErro.Add(agendamento);
                    continue;
                }

                if (await criarAgendamentoServiceWrapper.AgendamentosRepository.ChecaSeExisteConflito(agendamento))
                {
                    Erros.Add("Conflito de horário com outro agendamento.");
                    agendamentosComErro.Add(agendamento);
                    continue;
                }

                await criarAgendamentoServiceWrapper.AgendamentosRepository.CriarAgendamento(agendamento);
                agendamentosCriados.Add(agendamento);
            }

            List<AgendamentosModel> agendamentosDoDia = [.. agendamentosCriados.Where(a => a.Data == hoje)];

            await verificarEnvioEmailDia.EnviarEmailAgendamentoDiaLabInformatica(agendamentosDoDia);
            await verificarEnvioEmailDia.EnviarEmailAgendamentoDiaSuporteSom(agendamentosDoDia);
            await criarAgendamentoServiceWrapper.EmailService.EnviarEmail(
                [.. agendamentosCriados.Select(a => a.FuncionarioName).Distinct()],
                "Confirmação de Agendamento",
                CriarCorpoEmail.GerarCorpoConfirmacaoAgendamento(agendamentosCriados)
            );

            return new ServiceResponse<ResultadoAgendamentoResposta>
            {
                Dados = new ResultadoAgendamentoResposta
                {
                    Criados = agendamentosCriados,
                    Conflitados = agendamentosComErro,
                },
                Mensagem = agendamentosComErro.Count != 0
                    ? $"Os agendamentos listados não puderam ser criados por: {string.Join(", ", Erros)}"
                    : "Todos os agendamentos foram criados com sucesso.",
                Sucesso = true
            };
        }
    }
}
