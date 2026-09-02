using authAPI.AgendamentosNotebooks;
using authAPI.AgendamentosNotebooks.Interface;
using authAPI.DiasBloqueados;
using authAPI.DiasBloqueados.Interface;
using authAPI.Email;
using authAPI.Exceptions;
using authAPI.Models;
using authAPI.Notebooks.Interface;
using authAPI.Notebooks.Validadores;
using authAPI.Security;

namespace authAPI.Notebooks
{
    public class NotebooksService(
        EmailService emailService,
        NotebooksValidador notebooksValidador,
        INotebooksRepository notebooksRepository,
        IDiasBloqueadosRepository diasBloqueadosRepository,
        IAgendamentosNotebooksRepository agendamentosNotebooksRepository,
        CurrentUserService currentUserService
    ) : INotebooksInterface
    {
        public async Task<ServiceResponse<List<NotebooksModel>>> BuscarTodosOsNotebooks()
        {
            List<NotebooksModel> notebooks = await notebooksRepository.BuscarTodosOsNotebooks();

            if (notebooks == null || notebooks.Count == 0)
            {
                return new ServiceResponse<List<NotebooksModel>>
                {
                    Dados = null,
                    Mensagem = "Nenhum notebook encontrado!",
                    Sucesso = false
                };
            }

            return new ServiceResponse<List<NotebooksModel>>
            {
                Dados = notebooks,
                Mensagem = "Notebooks encontrados com sucesso!",
                Sucesso = true
            };
        }
        public async Task<ServiceResponse<NotebooksModel>> BuscarNotebooksPorPatrimonio(string patrimonio)
        {

            NotebooksModel? notebook = await notebooksRepository.BuscarNotebookPorPatrimonio(patrimonio);

            if (notebook == null)
            {
                return new ServiceResponse<NotebooksModel>
                {
                    Dados = null,
                    Mensagem = "Notebook não encontrado!",
                    Sucesso = false
                };
            }

            return new ServiceResponse<NotebooksModel>
            {
                Dados = notebook,
                Mensagem = "Notebook encontrado com sucesso!",
                Sucesso = true
            };
        }
        public async Task<ServiceResponse<List<NotebooksModel>>> BuscarDisponabilidadeDeAgendamentoDia(DateOnly data, TimeSpan horarioInicio, TimeSpan horarioFim)
        {
            await notebooksValidador.ValidarEntradaDisponibilidadeDia(data, horarioInicio, horarioFim);

            TimeSpan inicioComBuffer = horarioInicio.Subtract(TimeSpan.FromMinutes(50));
            TimeSpan fimComBuffer = horarioFim.Add(TimeSpan.FromMinutes(50));

            if (await diasBloqueadosRepository.BuscarDiaBloqueadoPorDataAgendamentoSalaNotebook(data))
            {
                return new ServiceResponse<List<NotebooksModel>>
                {
                    Dados = null,
                    Mensagem = "Data bloqueada para agendamentos de notebooks.",
                    Sucesso = false
                };
            }

            if (inicioComBuffer < TimeSpan.Zero)
                inicioComBuffer = TimeSpan.Zero;

            if (fimComBuffer > TimeSpan.FromHours(23).Add(TimeSpan.FromMinutes(59).Add(TimeSpan.FromSeconds(59))))
                fimComBuffer = new TimeSpan(23, 59, 59);

            List<string> agendamentosDia = await agendamentosNotebooksRepository.BuscarAgendamentosSobrepondoDiaUnico
                (data, inicioComBuffer, fimComBuffer, horarioInicio, horarioFim);

            List<NotebooksModel> NotebooksDisponiveis = await notebooksRepository.BuscarNotebooksDisponiveis(agendamentosDia);

            return new ServiceResponse<List<NotebooksModel>>
            {
                Dados = NotebooksDisponiveis,
                Mensagem = "Busca concluída com sucesso!",
                Sucesso = true
            };
        }
        public async Task<ServiceResponse<List<NotebooksModel>>> BuscarDisponabilidadeDeAgendamentoVariosDias(DateOnly data, DateOnly dataEntrega)
        {
            await notebooksValidador.ValidarEntradaDisponibilidadeVariosDias(data, dataEntrega);

            List<DateOnly> datasBloqueadas = await diasBloqueadosRepository.BuscarDiasBloqueadosEntreDatas(data, dataEntrega);

            if (datasBloqueadas.Count > 0)
            {
                string dias = string.Join(", ", datasBloqueadas.Select(d => d.ToString("dd/MM/yyyy")));
                return new ServiceResponse<List<NotebooksModel>>
                {
                    Dados = null,
                    Mensagem = $"Existem datas bloqueadas para agendamento! {dias}",
                    Sucesso = false
                };
            }

            List<string> NotebooksIndisponiveis = await agendamentosNotebooksRepository.BuscarAgendamentosSobrepondoVariosDias(data, dataEntrega);

            List<NotebooksModel> notebooks = await notebooksRepository.BuscarNotebooksDisponiveis(NotebooksIndisponiveis);

            return new ServiceResponse<List<NotebooksModel>>
            {
                Dados = notebooks,
                Mensagem = "Notebooks disponiveis listados",
                Sucesso = true
            };
        }
        public async Task<ServiceResponse<NotebooksModel>> AlterarNotebook(string patrimonio, NotebooksModel alteradoNotebook)
        {
            await currentUserService.EnsureAdmin();

            NotebooksModel? notebook = await notebooksRepository.BuscarNotebookPorPatrimonio(patrimonio)
                ?? throw new NotFoundException("Notebook não encontrado!");

            if (!string.IsNullOrWhiteSpace(alteradoNotebook.Patrimonio))
            {
                notebook.Patrimonio = alteradoNotebook.Patrimonio;
            }

            if (!string.IsNullOrWhiteSpace(alteradoNotebook.Model))
            {
                notebook.Model = alteradoNotebook.Model;
            }

            if (!string.IsNullOrWhiteSpace(alteradoNotebook.Observacao))
            {
                notebook.Observacao = alteradoNotebook.Observacao;
            }

            notebook.Disponivel = alteradoNotebook.Disponivel;

            await notebooksRepository.AlterarNotebook(notebook);

            return new ServiceResponse<NotebooksModel>
            {
                Dados = notebook,
                Mensagem = "Notebook alterado com sucesso!",
                Sucesso = true
            };
        }
        public async Task<ServiceResponse<NotebooksModel>> CadastrarNotebook(NotebooksModel novoNotebook)
        {
            await currentUserService.EnsureAdmin();

            if (novoNotebook == null)
            {
                return new ServiceResponse<NotebooksModel>
                {
                    Dados = null,
                    Mensagem = "Dados do notebook não podem ser nulos!",
                    Sucesso = false
                };
            }

            await notebooksRepository.CadastrarNotebook(novoNotebook);

            return new ServiceResponse<NotebooksModel>
            {
                Dados = novoNotebook,
                Mensagem = "Notebook cadastrado com sucesso!",
                Sucesso = true
            };
        }
        public async Task<ServiceResponse<NotebooksModel>> DeletarNotebook(string patrimonio)
        {
            await currentUserService.EnsureAdmin();

            NotebooksModel? notebook = await notebooksRepository.BuscarNotebookPorPatrimonio(patrimonio)
                ?? throw new NotFoundException("Notebook não encontrado!");

            await notebooksRepository.DeletarNotebook(notebook);

            List<AgendamentosNotebooksModel> agendamentosNotebook = await agendamentosNotebooksRepository.BuscarAgendamentoNotebooksPorPatrimonio(patrimonio);

            if (agendamentosNotebook.Count > 0)
            {
                List<string> agendamentosUsuarios = [.. agendamentosNotebook.Select(x => x.FuncionarioName).Distinct()];

                await agendamentosNotebooksRepository.InativarAgendamento(agendamentosNotebook);

                foreach (string usuario in agendamentosUsuarios)
                {
                    List<AgendamentosNotebooksModel> agendamentoUsuario = [.. agendamentosNotebook.Where(x => x.FuncionarioName == usuario)];

                    await emailService.EnviarEmail(
                        [usuario],
                        "Cancelamento por desativação",
                        CriarCorpoEmail.GerarCorpoCancelamentoPorDesativacaoAgendamentoNotebooks(agendamentoUsuario)
                    );
                }
            }

            return new ServiceResponse<NotebooksModel>
            {
                Dados = notebook,
                Mensagem = "Notebook deletado com sucesso!",
                Sucesso = true
            };
        }
        public async Task<ServiceResponse<NotebooksModel>> MudarDisponibilidadeNotebook(bool disponivel, string patrimonio)
        {
            await currentUserService.EnsureAdmin();

            NotebooksModel? notebook = await notebooksRepository.BuscarNotebookPorPatrimonio(patrimonio)
                 ?? throw new NotFoundException("Notebook não encontrado!");

            notebook.Disponivel = disponivel;

            await notebooksRepository.AlterarNotebook(notebook);

            List<AgendamentosNotebooksModel> agendamentosNotebook = await agendamentosNotebooksRepository.BuscarAgendamentoNotebooksPorPatrimonio(patrimonio);

            if (agendamentosNotebook.Count > 0)
            {
                List<string> agendamentosUsuarios = [.. agendamentosNotebook.Select(x => x.FuncionarioName).Distinct()];

                await agendamentosNotebooksRepository.InativarAgendamento(agendamentosNotebook);

                foreach (string usuario in agendamentosUsuarios)
                {
                    List<AgendamentosNotebooksModel> agendamentoUsuario = [.. agendamentosNotebook.Where(x => x.FuncionarioName == usuario)];

                    await emailService.EnviarEmail(
                        [usuario],
                        "Cancelamento por desativação",
                        CriarCorpoEmail.GerarCorpoCancelamentoPorDesativacaoAgendamentoNotebooks(agendamentoUsuario)
                    );
                }
            }

            return new ServiceResponse<NotebooksModel>
            {
                Dados = notebook,
                Mensagem = "Disponibilidade do notebook alterada com sucesso!",
                Sucesso = true
            };
        }

    }
}
