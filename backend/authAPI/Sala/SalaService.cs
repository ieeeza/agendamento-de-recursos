namespace authAPI.Sala
{
    using authAPI.AgendamentosSala;
    using authAPI.AgendamentosSala.Interface;
    using authAPI.Email;
    using authAPI.Models;
    using authAPI.Sala.DTOs;
    using authAPI.Sala.Interface;
    using authAPI.Security;
    using Microsoft.AspNetCore.Mvc;

    public class SalaService(
        ISalaRepository salaRepository,
        IAgendamentosRepository agendamentosRepository,
        EmailService emailService,
        CurrentUserService currentUserService) : ISalaInterface
    {
        public async Task<ServiceResponse<List<SalaModel>>> BuscarTodasAsSalas()
        {
            List<SalaModel> salas = await salaRepository.BuscaTodasAsSalas();

            if (salas == null || salas.Count == 0)
            {
                return new ServiceResponse<List<SalaModel>>
                {
                    Dados = null,
                    Mensagem = "Nenhuma sala encontrada",
                    Sucesso = false
                };
            }

            return new ServiceResponse<List<SalaModel>>
            {
                Dados = salas,
                Mensagem = "Salas encontradas",
                Sucesso = true
            };
        }
        public async Task<ServiceResponse<SalaModel>> CadastrarSalas(SalaModel novaSala)
        {
            await currentUserService.EnsureAdmin();

            if (novaSala == null)
            {
                return new ServiceResponse<SalaModel>
                {
                    Dados = null,
                    Mensagem = "Dados da sala não fornecidos",
                    Sucesso = false
                };
            }

            await salaRepository.CriarSala(novaSala);

            return new ServiceResponse<SalaModel>
            {
                Dados = novaSala,
                Mensagem = "Sala cadastrada com sucesso",
                Sucesso = true
            };
        }
        public async Task<ServiceResponse<SalaModel>> AtualizarSala([FromBody] SalaRequisicaoDto salaRequisicao)
        {
            await currentUserService.EnsureAdmin();

            SalaModel? sala = await salaRepository.BuscarSalaPorNome(salaRequisicao.SalaName);

            if (sala == null)
            {
                return new ServiceResponse<SalaModel>
                {
                    Dados = null,
                    Mensagem = "Sala não encontrada",
                    Sucesso = false
                };
            }

            sala.SalaDescription = salaRequisicao.SalaDescription;
            sala.DataAlteracao = DateTime.UtcNow;

            await salaRepository.AtualizarSala(sala);

            return new ServiceResponse<SalaModel>
            {
                Dados = sala,
                Mensagem = "Sala atualizada com sucesso",
                Sucesso = true
            };
        }
        public async Task<ServiceResponse<SalaModel>> DeletarSala(string salaNome)
        {
            await currentUserService.EnsureAdmin();

            SalaModel? sala = await salaRepository.BuscarSalaPorNome(salaNome);

            if (sala == null)
            {
                return new ServiceResponse<SalaModel>
                {
                    Dados = null,
                    Mensagem = "Sala não encontrada",
                    Sucesso = false
                };
            }

            List<AgendamentosModel> agendamentosSala = await agendamentosRepository.BuscarAgendamentosAtivosPorNomeSala(salaNome);

            if (agendamentosSala.Count > 0)
            {
                List<string> agendamentosUsuarios = [.. agendamentosSala.Select(x => x.FuncionarioName).Distinct()];

                await agendamentosRepository.InativarAgendamentos(agendamentosSala);

                foreach (string usuario in agendamentosUsuarios)
                {
                    List<AgendamentosModel> agendamentoDoUsuario = [.. agendamentosSala.Where(x => x.FuncionarioName == usuario)];

                    await emailService.EnviarEmail(
                        [usuario],
                        "Cancelamento devido a indisponibilidade",
                        CriarCorpoEmail.GerarCorpoCancelamentoPorDesativacaoAgendamentoSala(agendamentoDoUsuario)
                    );
                }
            }

            await salaRepository.DeletarSala(sala);

            return new ServiceResponse<SalaModel>
            {
                Dados = sala,
                Mensagem = "Sala deletada com sucesso",
                Sucesso = true
            };
        }
        public async Task<ServiceResponse<List<SalaModel>>> BuscarSalasDisponiveis(DateOnly data, TimeSpan horarioInicio, TimeSpan horarioFim)
        {
            List<SalaModel> salasDisponiveis = await salaRepository.BuscaSalasDisponiveis(data, horarioInicio, horarioFim);

            return new ServiceResponse<List<SalaModel>>
            {
                Dados = salasDisponiveis,
                Mensagem = "Salas disponíveis encontradas",
                Sucesso = true
            };
        }

    }
}
