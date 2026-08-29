using authAPI.AgendamentosSala.Interface;
using authAPI.AgendamentosSalaDesejado.Interface;
using authAPI.Sala;
using authAPI.Sala.Interface;

namespace authAPI.AgendamentosSalaDesejado.DomainServices
{
    public class CriarAgendamentoDesejadoVerificacoes(
        IAgendamentosSalaDesejadoRepositoryInterface agendamentosSalaDesejadoRepository,
        ISalaRepository salaRepository,
        IAgendamentosRepository agendamentosRepository
    )
    {
        public async Task<string> Verificar(AgendamentosSalaDesejadoModel agendamento)
        {
            List<SalaModel> salas = await salaRepository.BuscaTodasAsSalas();

            if (!salas.Any(s => s.SalaName.Equals(agendamento.Sala, StringComparison.OrdinalIgnoreCase)))
                return "A sala informada não existe.";

            if (await agendamentosSalaDesejadoRepository.VerificarSeJaExisteAgendamentosDesejadoParaFuncionario(agendamento))
                return "Já existe um agendamento desejado ativo para este funcionário, sala, data e horário.";

            if (!await agendamentosRepository.ChecaSeExisteConflitoParametros(agendamento.Sala, agendamento.Data, agendamento.Inicio, agendamento.Fim))
                return "O Agendamento que você esta tentando desejar está livre, por favor faça o agendamento normalmente!";

            return "Ok";
        }
    }
}
