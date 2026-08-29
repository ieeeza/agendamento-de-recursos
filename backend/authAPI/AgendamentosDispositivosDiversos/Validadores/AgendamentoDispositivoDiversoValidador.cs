using authAPI.AgendamentosDispositivosDiversos.Interface;
using authAPI.DispositivosDiversos.Interface;
using authAPI.Exceptions;
using authAPI.Funcionario.Interface;
using FluentValidation;

namespace authAPI.AgendamentosDispositivosDiversos.Validadores
{
    public class AgendamentoDispositivoDiversoValidador(
        IFuncionarioRepositoryInterface funcionarioRepository,
        IDispositivosDiversosRepositoryInterface dispositivosDiversosRepository,
        IAgendamentosDispositivosDiversosRepository agendamentosDispositivosDiversosRepository,
        IValidator<AgendamentosDispositivosDiversosModel> validarEntradasAgendamentoDispositivoDiverso
    )
    {
        public async Task ValidarNovosAgendamentosDispositivosDiversos(List<AgendamentosDispositivosDiversosModel> agendamentos)
        {
            if (!await funcionarioRepository.ChecaSeFuncionarioExisteAtivo(agendamentos[0].EmailFuncionario))
                throw new NotFoundException("Funcionário não encontrado");

            foreach (AgendamentosDispositivosDiversosModel agendamento in agendamentos)
            {
                FluentValidation.Results.ValidationResult resultado = await validarEntradasAgendamentoDispositivoDiverso.ValidateAsync(agendamento);

                if (!resultado.IsValid)
                    throw new BadRequestException($"Entradas inválidas para o agendamento: {string.Join("; ", resultado.Errors.Select(e => e.ErrorMessage))}");

                if (!await dispositivosDiversosRepository.ChecaSeDispositivoDiversoExisteAtivoAsync(agendamento.Patrimonio))
                    throw new NotFoundException($"Dispositivo com patrimônio {agendamento.Patrimonio} não encontrado ou inativo");

                if (await agendamentosDispositivosDiversosRepository.AgendamentoExiste(agendamento))
                    throw new BadRequestException("Já existe um agendamento para esse dispositivo nesse horário");
            }
        }
    }
}
