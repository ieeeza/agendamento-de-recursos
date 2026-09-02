using authAPI.AgendamentosSala;
using authAPI.AgendamentosSala.CriarAgendamentosSala;
using authAPI.AgendamentosSala.Interface;
using authAPI.AgendamentosSalaDesejado.DomainServices;
using authAPI.AgendamentosSalaDesejado.Interface;
using authAPI.Exceptions;
using authAPI.Funcionario.Interface;
using authAPI.Models;
using FluentValidation;
using authAPI.Security;

namespace authAPI.AgendamentosSalaDesejado
{
    public class AgendamentosSalaDesejadoService(
        IAgendamentosSalaDesejadoRepositoryInterface agendamentosSalaDesejadoRepository,
        IFuncionarioRepositoryInterface funcionarioRepository,
        IAgendamentosRepository agendamentosRepository,
        IValidator<AgendamentosSalaDesejadoModel> agendamentoDesejadoValidador,
        CriarAgendamentoDesejadoVerificacoes criarAgendamentoDesejadoVerificacoes,
        CurrentUserService currentUserService
    ) : IAgendamentosSalaDesejadoInterface
    {
        public async Task<ServiceResponse<bool>> ApagarAgendamentoDesejadoAsync(int id)
        {
            if (id <= 0)
                throw new BadRequestException("Informe um ID válido");

            AgendamentosSalaDesejadoModel? agendamento = await agendamentosSalaDesejadoRepository.BuscarAgendamentoPorId(id)
                ?? throw new NotFoundException("Agendamento desejado não encontrado.");

            await currentUserService.EnsureSelfOrAdmin(agendamento.FuncionarioName);

            await agendamentosSalaDesejadoRepository.ApagarAgendamentoDesejadoAsync(agendamento);

            return new ServiceResponse<bool>
            {
                Dados = true,
                Mensagem = "Agendamento desejado apagado com sucesso.",
                Sucesso = true
            };
        }

        public async Task<ServiceResponse<string>> CriarAgendamentoDesejadoAsync(AgendamentosSalaDesejadoModel agendamento)
        {
            agendamento.Id = 0;
            agendamento.FuncionarioName = (await currentUserService.GetRequiredUser()).Name;
            agendamento.Ativo = true;

            FluentValidation.Results.ValidationResult resultado = await agendamentoDesejadoValidador.ValidateAsync(agendamento);

            if (!resultado.IsValid)
                throw new BadRequestException(string.Join(" | ", resultado.Errors.Select(e => e.ErrorMessage)));

            await funcionarioRepository.ChecaSeUsuarioExistePorEmail(agendamento.FuncionarioName);

            string mensagemVerificacao = await criarAgendamentoDesejadoVerificacoes.Verificar(agendamento);

            if (mensagemVerificacao != "Ok")
            {
                return new ServiceResponse<string>
                {
                    Dados = null,
                    Mensagem = mensagemVerificacao,
                    Sucesso = false
                };
            }

            await agendamentosSalaDesejadoRepository.CriaAgendamentosSalaDesejadoAsync(agendamento);

            return new ServiceResponse<string>
            {
                Dados = null,
                Mensagem = "Agendamento desejado criado com sucesso.",
                Sucesso = true
            };
        }

        public async Task InativarAgendamentoDesejadoAsync()
        {
            List<AgendamentosSalaDesejadoModel> agendamentosDesejadosParaDesativar = await agendamentosSalaDesejadoRepository.BuscarAgendamentosPassados();
            await agendamentosSalaDesejadoRepository.InativarVariosAgendamentoDesejadoAsync(agendamentosDesejadosParaDesativar);
        }

        public async Task<ServiceResponse<List<AgendamentosSalaDesejadoModel>>> ListarAgendamentosDesejadoAtivoAsync()
        {
            await currentUserService.EnsureAdmin();

            List<AgendamentosSalaDesejadoModel> agendamentosDesejadoAtivos = await agendamentosSalaDesejadoRepository.ListarAgendamentosDesejadoAtivoAsync();

            if (agendamentosDesejadoAtivos == null || agendamentosDesejadoAtivos.Count == 0)
            {
                return new ServiceResponse<List<AgendamentosSalaDesejadoModel>>
                {
                    Dados = null,
                    Mensagem = "Nenhum agendamento desejado ativo encontrado.",
                    Sucesso = false
                };
            }

            return new ServiceResponse<List<AgendamentosSalaDesejadoModel>>
            {
                Dados = agendamentosDesejadoAtivos,
                Mensagem = "Agendamentos desejados ativos listados com sucesso.",
                Sucesso = true
            };
        }

        public async Task<ServiceResponse<List<AgendamentosSalaDesejadoModel>>> ListarAgendamentosDesejadoFuncionarioAsync(string email)
        {
            await currentUserService.EnsureSelfOrAdmin(email);
            await funcionarioRepository.ChecaSeUsuarioExistePorEmail(email);

            List<AgendamentosSalaDesejadoModel> agendamentosDesejadosUsuario =
                await agendamentosSalaDesejadoRepository.BuscarAgendamentosPorFuncionarioEmail(email);

            if (agendamentosDesejadosUsuario.Count == 0)
            {
                return new ServiceResponse<List<AgendamentosSalaDesejadoModel>>
                {
                    Dados = null,
                    Mensagem = "Nenhum agendamento desejado encontrado para o funcionário.",
                    Sucesso = false
                };
            }

            return new ServiceResponse<List<AgendamentosSalaDesejadoModel>>
            {
                Dados = agendamentosDesejadosUsuario,
                Mensagem = "Agendamentos desejados do funcionário listados com sucesso.",
                Sucesso = true
            };
        }

        public async Task ChecaSeSalaTemAGendamentoParaSerFeito(string sala)
        {
            List<AgendamentosSalaDesejadoModel> agendamentosDia =
                await agendamentosSalaDesejadoRepository.BuscarAgendamentosDesejadosAtivosParaSala(sala);

            if (agendamentosDia.Count == 0)
                return;

            foreach (AgendamentosSalaDesejadoModel agendamentoDia in agendamentosDia)
            {
                if (await agendamentosRepository.ChecaSeExisteConflitoParametros(agendamentoDia.Sala, agendamentoDia.Data, agendamentoDia.Inicio, agendamentoDia.Fim))
                    break;

                AgendamentosModel agendamentoConvertido = new()
                {
                    SalaName = agendamentoDia.Sala,
                    FuncionarioName = agendamentoDia.FuncionarioName,
                    Data = agendamentoDia.Data,
                    Descricao = agendamentoDia.Descricao,
                    HorarioInicio = agendamentoDia.Inicio,
                    HorarioTermino = agendamentoDia.Fim,
                    Som = agendamentoDia.Som,
                    Ativo = true
                };

                await agendamentosRepository.CriarAgendamento(agendamentoConvertido);
                await agendamentosSalaDesejadoRepository.ApagarAgendamentoDesejadoAsync(agendamentoDia);
            }
        }
    }
}
