using authAPI.Alertas.Interface;
using authAPI.Exceptions;
using authAPI.Funcionario.Interface;
using authAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace authAPI.Alertas
{
    public class AlertasService(IAlertasRepository alertasRepository, IFuncionarioRepositoryInterface funcionarioRepository) : IAlertasInterface
    {
        public async Task<ServiceResponse<List<AlertasModel>>> BuscarTodosOsAlertas()
        {
            List<AlertasModel> alertas = await alertasRepository.BuscarTodosOsAlertas();

            if (alertas == null || alertas.Count == 0)
            {
                return new ServiceResponse<List<AlertasModel>>
                {
                    Dados = null,
                    Mensagem = "Não há nenhum alerta ativo atualmente!",
                    Sucesso = true,
                };
            }

            return new ServiceResponse<List<AlertasModel>>
            {
                Dados = alertas,
                Mensagem = "Alertas listados com sucesso.",
                Sucesso = true,
            };
        }
        public async Task<ServiceResponse<AlertasModel>> CriarAlertas([FromBody] AlertasModel alerta)
        {
            await funcionarioRepository.ChecaSeUsuarioAdministrador(alerta.CriadoPor);

            if (string.IsNullOrEmpty(alerta.Titulo) || string.IsNullOrEmpty(alerta.Mensagem))
            {
                return new ServiceResponse<AlertasModel>
                {
                    Dados = null,
                    Mensagem = "Título e Mensagem são campos obrigatórios.",
                    Sucesso = false,
                };
            }

            await alertasRepository.CriarAlertas(alerta);

            return new ServiceResponse<AlertasModel>
            {
                Dados = null,
                Mensagem = "Alerta criado com sucesso.",
                Sucesso = true
            };
        }
        public async Task<ServiceResponse<bool>> DeletarAlertas(int id, string email)
        {
            await funcionarioRepository.ChecaSeUsuarioAdministrador(email);

            AlertasModel? alerta = await alertasRepository.BuscarAlertaPorId(id)
                ?? throw new NotFoundException("Alerta não encontrado!");

            await alertasRepository.DeletarAlertas(alerta);

            return new ServiceResponse<bool>
            {
                Dados = true,
                Mensagem = "Alerta deletado com sucesso.",
                Sucesso = true
            };

        }
    }
}