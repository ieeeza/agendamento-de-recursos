using authAPI.AgendamentosDispositivosDiversos.Interface;
using authAPI.AgendamentosNotebooks.Interface;
using authAPI.AgendamentosSala.Interface;
using authAPI.DiasBloqueados.Interface;
using authAPI.Exceptions;
using authAPI.Models;
using authAPI.Sala.Interface;
using authAPI.Security;
using authAPI.DataContext;
using System.Data;
using Microsoft.EntityFrameworkCore;

namespace authAPI.DiasBloqueados
{
    public class DiasBloqueadosService(
        IDiasBloqueadosRepository diasBloqueadosRepository,
        ISalaRepository salaRepository,
        IAgendamentosInterface agendamentosService,
        IAgendamentosNotebooksInterface agendamentosNotebooksService,
        IAgendamentosDispositivosDiversosInterface agendamentosDispositivosDiversosService,
        CurrentUserService currentUserService,
        ApplicationDbContext dbContext
    ) : IDiasBloqueadosInterface
    {
        public async Task<ServiceResponse<DiasBloqueadosModel>> ApagarDiaBloqueado(int id, string email)
        {
            DiasBloqueadosModel? diaBloqueado = await diasBloqueadosRepository.BuscarDiaBloqueadoPorId(id);

            await currentUserService.EnsureAdmin();
            await diasBloqueadosRepository.ApagaDiaBloqueado(diaBloqueado);

            return new ServiceResponse<DiasBloqueadosModel>
            {
                Dados = null,
                Mensagem = "Dia bloqueado apagado com sucesso.",
                Sucesso = true
            };
        }

        public async Task<ServiceResponse<DiasBloqueadosModel>> CriarDiaBloqueado(DiasBloqueadosModel diaBloqueado)
        {
            await currentUserService.EnsureAdmin();
            diaBloqueado.CriadoPor = (await currentUserService.GetRequiredUser()).Name;
            diaBloqueado.Id = 0;
            diaBloqueado.NomeSala = diaBloqueado.NomeSala.Trim().ToLowerInvariant();
            diaBloqueado.Ativo = true;

            if (diaBloqueado.DataFim < diaBloqueado.Data)
                throw new BadRequestException("A data final do bloqueio não pode ser anterior à data inicial.");

            if (string.IsNullOrWhiteSpace(diaBloqueado.Motivo))
                throw new BadRequestException("O motivo do bloqueio é obrigatório.");

            if (diaBloqueado.DataFim.DayNumber - diaBloqueado.Data.DayNumber > 366)
                throw new BadRequestException("O bloqueio não pode abranger mais de 367 dias.");

            if (diaBloqueado.NomeSala != "tudo" &&
                diaBloqueado.NomeSala != "todas" &&
                diaBloqueado.NomeSala != "notebooks" &&
                diaBloqueado.NomeSala != "dispositivos" &&
                !await salaRepository.ChecaSeSalaExiste(diaBloqueado.NomeSala))
                throw new NotFoundException("Sala não encontrada.");

            await using Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction transaction =
                await dbContext.Database.BeginTransactionAsync(IsolationLevel.Serializable);

            await diasBloqueadosRepository.CriarDiaBloqueado(diaBloqueado);

            if (diaBloqueado.NomeSala == "tudo")
            {
                await agendamentosService.ApagarAgendamentosSalaEntreDatas(diaBloqueado.Data, diaBloqueado.DataFim);
                await agendamentosNotebooksService.ApagarAgendamentosNotebooksEntreDatas(diaBloqueado.Data, diaBloqueado.DataFim);
                await agendamentosDispositivosDiversosService.ApagarAgendamentosDispositivosDiversosEntreDatas(diaBloqueado.Data, diaBloqueado.DataFim);
            }
            else if (diaBloqueado.NomeSala == "notebooks")
            {
                await agendamentosNotebooksService.ApagarAgendamentosNotebooksEntreDatas(diaBloqueado.Data, diaBloqueado.DataFim);
            }
            else if (diaBloqueado.NomeSala == "dispositivos")
            {
                await agendamentosDispositivosDiversosService.ApagarAgendamentosDispositivosDiversosEntreDatas(diaBloqueado.Data, diaBloqueado.DataFim);
            }
            else if (diaBloqueado.NomeSala == "todas")
            {
                await agendamentosService.ApagarAgendamentosSalaEntreDatas(diaBloqueado.Data, diaBloqueado.DataFim);
            }
            else
            {
                await agendamentosService.ApagarAgendamentosSalaEspecificaEntreDatas(diaBloqueado.NomeSala, diaBloqueado.Data, diaBloqueado.DataFim);
            }

            await transaction.CommitAsync();

            return new ServiceResponse<DiasBloqueadosModel>
            {
                Dados = diaBloqueado,
                Mensagem = "Bloqueio de dia criado com sucesso.",
                Sucesso = true
            };
        }

        public async Task<ServiceResponse<List<DiasBloqueadosModel>>> BuscarTodosOsDiasBloqueados()
        {
            List<DiasBloqueadosModel> diasBloqueados = await diasBloqueadosRepository.BuscarTodosOsDiasBloqueados();

            if (diasBloqueados == null)
            {
                return new ServiceResponse<List<DiasBloqueadosModel>>
                {
                    Dados = null,
                    Mensagem = "Nenhum dia bloqueado encontrado.",
                    Sucesso = false
                };
            }

            return new ServiceResponse<List<DiasBloqueadosModel>>
            {
                Dados = diasBloqueados,
                Mensagem = "Dias bloqueados buscados com sucesso.",
                Sucesso = true
            };

        }

        public async Task<ServiceResponse<DiasBloqueadosModel>> InativaDiaBloqueado(int id, string email)
        {
            DiasBloqueadosModel? diaBloqueado = await diasBloqueadosRepository.BuscarDiaBloqueadoPorId(id);

            await currentUserService.EnsureAdmin();
            await diasBloqueadosRepository.InativaDiaBloqueado(diaBloqueado);

            return new ServiceResponse<DiasBloqueadosModel>
            {
                Dados = null,
                Mensagem = "Dia bloqueado apagado com sucesso.",
                Sucesso = true
            };

        }
    }
}
