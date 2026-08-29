using authAPI.AgendamentosSala.CriarAgendamentosSala.DTOs;
using authAPI.Funcionario.Interface;
using authAPI.Sala.Interface;

namespace authAPI.AgendamentosSala.CriarAgendamentosSala.DomainService
{
    public class VerificarCriarAgendamentoFuncao(
        ISalaRepository salaRepository,
        IFuncionarioRepositoryInterface funcionarioRepository
    )
    {
        public async Task Verificar(AgendamentosSalaFuncao agendamento)
        {
            await salaRepository.ChecaSeSalaExistePorNome(agendamento.SalaNome);
            await funcionarioRepository.ChecaSeUsuarioExistePorEmail(agendamento.FuncionarioEmail);
        }
    }
}
