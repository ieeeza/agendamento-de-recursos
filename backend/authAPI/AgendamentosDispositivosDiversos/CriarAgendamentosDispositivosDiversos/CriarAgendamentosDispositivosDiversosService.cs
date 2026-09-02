using authAPI.AgendamentosDispositivosDiversos.Interface;
using authAPI.AgendamentosDispositivosDiversos.Validadores;
using authAPI.DiasBloqueados.Interface;
using authAPI.DispositivosDiversos;
using authAPI.DispositivosDiversos.Interface;
using authAPI.Email;
using authAPI.Exceptions;
using authAPI.Models;
using authAPI.Security;
using authAPI.DataContext;
using System.Data;
using Microsoft.EntityFrameworkCore;

namespace authAPI.AgendamentosDispositivosDiversos.CriarAgendamentosDispositivosDiversos
{
    public class CriarAgendamentosDispositivosDiversosService(
        AgendamentoDispositivoDiversoValidador agendamentoDispositivoDiversoValidador,
        IDiasBloqueadosRepository diasBloqueadosRepository,
        IDispositivosDiversosRepositoryInterface dispositivosDiversosRepository,
        EmailService emailService,
        IAgendamentosDispositivosDiversosRepository agendamentosDispositivosDiversosRepository,
        CurrentUserService currentUserService,
        ApplicationDbContext dbContext
    ) : ICriarAgendamentosDispositivosDiversosInterface
    {
        public async Task<ServiceResponse<List<AgendamentosDispositivosDiversosModel>>> CriarAgendamentosDispositivosDiversos(List<AgendamentosDispositivosDiversosModel> novosAgendamentos)
        {
            if (novosAgendamentos == null || novosAgendamentos.Count == 0)
                throw new BadRequestException("Nenhum agendamento fornecido. Por favor, envie pelo menos um agendamento para criar.");

            if (novosAgendamentos.Count > 100)
                throw new BadRequestException("É permitido criar no máximo 100 agendamentos por solicitação.");

            string currentUserEmail = (await currentUserService.GetRequiredUser()).Name;
            foreach (AgendamentosDispositivosDiversosModel agendamento in novosAgendamentos)
            {
                agendamento.Id = 0;
                agendamento.EmailFuncionario = currentUserEmail;
                agendamento.Ativo = true;
            }

            await using Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction transaction =
                await dbContext.Database.BeginTransactionAsync(IsolationLevel.Serializable);

            await agendamentoDispositivoDiversoValidador.ValidarNovosAgendamentosDispositivosDiversos(novosAgendamentos);

            List<AgendamentosDispositivosDiversosModel> agendamentosValidados = [];

            foreach (AgendamentosDispositivosDiversosModel novoAgendamento in novosAgendamentos)
            {
                if (await diasBloqueadosRepository.BuscarDiaBloqueadoPorDataAgendamentoDispositivo(novoAgendamento.Data))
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
            await transaction.CommitAsync();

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
