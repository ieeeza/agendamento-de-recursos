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
using authAPI.Security;
using authAPI.Funcoes.Interface;
using authAPI.FuncaoSala.Interface;
using authAPI.FuncaoSala.Enums;
using authAPI.Sala.Interface;

namespace authAPI.AgendamentosSala
{
    public class AgendamentosService
        (
            EmailService emailService,
            IAgendamentosRepository agendamentosRepository,
            IDiasBloqueadosRepository diasBloqueadosRepository,
            IFuncionarioFuncoesRepositoryInterface funcionarioFuncoesRepository,
            IAgendamentosSalaDesejadoInterface agendamentosSalaDesejadoService,
            IValidator<AgendamentosModel> validarEntradasAgendamentos,
            IConfiguration configuration,
            CurrentUserService currentUserService,
            IFuncoesRepositoryInterface funcoesRepository,
            IFuncionarioFuncaoSalaPermissaoRepositoryInterface permissaoRepository,
            IFuncionarioFuncaoSalaPermitidaRepositoryInterface salaPermitidaRepository,
            ISalaRepository salaRepository
        ) : IAgendamentosInterface
    {
        public async Task<ServiceResponse<List<AgendamentosModel>>> BuscarAgendamentosAtivosPorSalaData(string sala, DateOnly data)
        {
            DiasBloqueadosModel? diaBloqueado = await diasBloqueadosRepository.BuscarDiaBloqueadoPorDataESalaAgendamentoSala(data, sala);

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

            Funcionario.FuncionarioModel currentUser = await currentUserService.GetRequiredUser();
            if (!currentUser.IsAdmin && agendamentos.Any(x => !string.Equals(x.FuncionarioName, currentUser.Name, StringComparison.OrdinalIgnoreCase)))
                throw new ForbiddenException("Acesso negado a agendamentos de outro funcionário.");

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
            Funcionario.FuncionarioModel currentUser = await currentUserService.GetRequiredUser();
            AgendamentosModel? agendamento = await agendamentosRepository.BuscarAgendamentoAtivoPorIdEmail(id, currentUser.Name)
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
            await currentUserService.EnsureAdmin();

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

            Funcionario.FuncionarioModel currentUser = await currentUserService.GetRequiredUser();

            foreach (AgendamentosModel requestAgendamento in agendamentos)
            {
                AgendamentosModel agendamento = await agendamentosRepository.BuscaAgendamentoAtivoPorID(requestAgendamento.Id)
                    ?? throw new NotFoundException($"Agendamento {requestAgendamento.Id} não encontrado.");

                if (!currentUser.IsAdmin)
                    await EnsureCanCancelForRole(currentUser.Name, agendamento.SalaName);

                FluentValidation.Results.ValidationResult result = await validarEntradasAgendamentos.ValidateAsync(agendamento);

                if (!result.IsValid)
                    throw new BadRequestException($"Entradas inválidas para o agendamento: {string.Join("; ", result.Errors.Select(e => e.ErrorMessage))}");

                await agendamentosRepository.ApagarAgendamento(agendamento);
                
                await emailService.EnviarEmail([agendamento.FuncionarioName],
                "Cancelamento de Agendamento",
                CriarCorpoEmail.GerarCorpoCancelamentoAgendamentoSalaFuncionario(
                    agendamento,
                    currentUser.Name,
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

        private async Task EnsureCanCancelForRole(string email, string salaNome)
        {
            List<FuncionarioFuncoes.FuncionarioFuncoesModel> funcoesDoFuncionario =
                await funcionarioFuncoesRepository.ListarFuncoesDoFuncionario(email);
            Sala.SalaModel sala = await salaRepository.BuscarSalaPorNome(salaNome)
                ?? throw new NotFoundException("Sala não encontrada.");

            foreach (FuncionarioFuncoes.FuncionarioFuncoesModel atribuicao in funcoesDoFuncionario)
            {
                Funcoes.FuncoesModel? funcao = await funcoesRepository.BuscarFuncaoPeloNomeAsync(atribuicao.FuncaoNome);
                if (funcao is null) continue;

                FuncaoSala.Models.FuncionarioFuncaoSalaPermissaoModel? permissao =
                    await permissaoRepository.ObterPermissaoPorFuncaoId(funcao.Id);
                if (permissao is null || !permissao.Ativo || !permissao.PodeCancelar) continue;

                if (permissao.Escopo == EscopoSalaEnum.Todas)
                    return;

                List<FuncaoSala.Models.FuncionarioFuncaoSalaPermitidaModel> salasPermitidas =
                    await salaPermitidaRepository.ObterSalasPorFuncionarioPermissaoId(permissao.Id);
                if (salasPermitidas.Any(x => x.Ativo && x.SalaId == sala.Id))
                    return;
            }

            throw new ForbiddenException("Nenhuma função atribuída possui permissão para cancelar agendamentos desta sala.");
        }
    }
}
