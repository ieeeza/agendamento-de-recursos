using authAPI.AgendamentosDispositivosDiversos.Interface;
using authAPI.AgendamentosDispositivosDiversos.Validadores;
using authAPI.DiasBloqueados.Interface;
using authAPI.DispositivosDiversos;
using authAPI.DispositivosDiversos.Interface;
using authAPI.Email;
using authAPI.Exceptions;
using authAPI.Models;

namespace authAPI.AgendamentosDispositivosDiversos.CriarAgendamentosDispositivosDiversos
{
    public class CriarAgendamentosDispositivosDiversosService(
        AgendamentoDispositivoDiversoValidador agendamentoDispositivoDiversoValidador,
        IDiasBloqueadosRepository diasBloqueadosRepository,
        IDispositivosDiversosRepositoryInterface dispositivosDiversosRepository,
        EmailService emailService,
        IAgendamentosDispositivosDiversosRepository agendamentosDispositivosDiversosRepository
    ) : ICriarAgendamentosDispositivosDiversosInterface
    {
        public async Task<ServiceResponse<List<AgendamentosDispositivosDiversosModel>>> CriarAgendamentosDispositivosDiversos(List<AgendamentosDispositivosDiversosModel> novosAgendamentos)
        {
            if (novosAgendamentos == null || novosAgendamentos.Count == 0)
                throw new BadRequestException("Nenhum agendamento fornecido. Por favor, envie pelo menos um agendamento para criar.");

            await agendamentoDispositivoDiversoValidador.ValidarNovosAgendamentosDispositivosDiversos(novosAgendamentos);

            List<AgendamentosDispositivosDiversosModel> agendamentosValidados = [];

            foreach (AgendamentosDispositivosDiversosModel novoAgendamento in novosAgendamentos)
            {
                if (await diasBloqueadosRepository.VerificarSeDataSobrepoe(novoAgendamento.Data))
                {
                    return new ServiceResponse<List<AgendamentosDispositivosDiversosModel>>
                    {
                        Dados = null,
                        Mensagem = $"A data {novoAgendamento.Data:dd/MM/yyyy} é um dia bloqueado. Por favor, escolha outra data.",
                        Sucesso = false
                    };
                }

                DispositivosDiversosModel dispositivo =
                    await dispositivosDiversosRepository.GetDispositivoDiversoByPatrimonioAsync(novoAgendamento.Patrimonio)
                    ?? throw new NotFoundException($"Dispositivo com patrimônio {novoAgendamento.Patrimonio} não encontrado");

                novoAgendamento.Nome = dispositivo.Nome;
                novoAgendamento.Ativo = true;
                agendamentosValidados.Add(novoAgendamento);
            }

            await agendamentosDispositivosDiversosRepository.CriarAgendamentos(agendamentosValidados);

            await emailService.EnviarEmail(
                [novosAgendamentos[0].EmailFuncionario],
                "Confirmação de agendamento de dispositivos diversos",
                CriarCorpoEmail.GerarCorpoConfirmacaoAgendamentoDispositivosDiversos(agendamentosValidados)
            );

            return new ServiceResponse<List<AgendamentosDispositivosDiversosModel>>
            {
                Dados = agendamentosValidados,
                Mensagem = "Agendamentos salvos com sucesso.",
                Sucesso = true,
            };
        }
    }
}
