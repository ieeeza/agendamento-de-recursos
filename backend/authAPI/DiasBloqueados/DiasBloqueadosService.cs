using authAPI.AgendamentosDispositivosDiversos.Interface;
using authAPI.AgendamentosNotebooks.Interface;
using authAPI.AgendamentosSala.Interface;
using authAPI.DiasBloqueados.Interface;
using authAPI.Exceptions;
using authAPI.Funcionario.Interface;
using authAPI.Models;
using authAPI.Sala.Interface;

namespace authAPI.DiasBloqueados
{
    public class DiasBloqueadosService(
        IDiasBloqueadosRepository diasBloqueadosRepository,
        IFuncionarioRepositoryInterface funcionarioRepository,
        ISalaRepository salaRepository,
        IAgendamentosInterface agendamentosService,
        IAgendamentosNotebooksInterface agendamentosNotebooksService,
        IAgendamentosDispositivosDiversosInterface agendamentosDispositivosDiversosService
    ) : IDiasBloqueadosInterface
    {
        public async Task<ServiceResponse<DiasBloqueadosModel>> ApagarDiaBloqueado(int id, string email)
        {
            DiasBloqueadosModel? diaBloqueado = await diasBloqueadosRepository.BuscarDiaBloqueadoPorId(id);

            await funcionarioRepository.ChecaSeUsuarioAdministrador(email);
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
            if (diaBloqueado.NomeSala != "tudo" &&
                diaBloqueado.NomeSala != "todas" &&
                diaBloqueado.NomeSala != "notebooks" &&
                diaBloqueado.NomeSala != "dispositivos" &&
                !await salaRepository.ChecaSeSalaExiste(diaBloqueado.NomeSala))
                throw new NotFoundException("Sala não encontrada.");

            await funcionarioRepository.ChecaSeUsuarioAdministrador(diaBloqueado.CriadoPor);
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

            await funcionarioRepository.ChecaSeUsuarioAdministrador(email);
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
