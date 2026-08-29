using authAPI.AgendamentosSala.CriarAgendamentosSala.DTOs;
using authAPI.AgendamentosSala.Interface;
using authAPI.DiasBloqueados.Interface;
using authAPI.Email;
using authAPI.Funcionario.Interface;
using authAPI.Funcoes.Interface;
using authAPI.Sala.Interface;
using FluentValidation;

namespace authAPI.AgendamentosSala.CriarAgendamentosSala.wrappers
{
    public class CriarAgendamentoServiceWrapper(
        IFuncionarioRepositoryInterface funcionarioRepository,
        IDiasBloqueadosRepository diasBloqueadosRepository,
        ISalaRepository salaRepository,
        IAgendamentosRepository agendamentosRepository,
        IFuncoesRepositoryInterface funcoesRepository,
        IValidator<AgendamentosSalaFuncao> validarCriarAgendamentoSalaFuncaoValidator,
        EmailService emailService,
        IConfiguration configuration
    )
    {
        public IFuncionarioRepositoryInterface FuncionarioRepository { get; } = funcionarioRepository;
        public IDiasBloqueadosRepository DiasBloqueadosRepository { get; } = diasBloqueadosRepository;
        public ISalaRepository SalaRepository { get; } = salaRepository;
        public IAgendamentosRepository AgendamentosRepository { get; } = agendamentosRepository;
        public IFuncoesRepositoryInterface FuncoesRepository { get; } = funcoesRepository;
        public IValidator<AgendamentosSalaFuncao> ValidarCriarAgendamentoSalaFuncaoValidator { get; } = validarCriarAgendamentoSalaFuncaoValidator;
        public EmailService EmailService { get; } = emailService;
        public IConfiguration Configuration { get; } = configuration;
    }
}
