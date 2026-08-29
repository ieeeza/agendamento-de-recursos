using authAPI.Exceptions;

namespace authAPI.Notebooks.Validadores
{
    public class NotebooksValidador
    {
        readonly DateOnly hoje = DateOnly.FromDateTime(DateTime.Now);

        public Task ValidarEntradaDisponibilidadeDia(DateOnly data, TimeSpan horarioInicio, TimeSpan horarioFim)
        {
            if (data < hoje)
                throw new BadRequestException("A data do agendamento não pode ser menor que a data atual.");

            if (horarioInicio >= horarioFim)
                throw new BadRequestException("O horário de início deve ser menor que o horário de fim.");

            return Task.CompletedTask;
        }

        public Task ValidarEntradaDisponibilidadeVariosDias(DateOnly data, DateOnly dataEntrega)
        {
            if (data < hoje)
                throw new BadRequestException("A data do agendamento não pode ser menor que a data atual.");
            if (dataEntrega < hoje)
                throw new BadRequestException("A data de entrega não pode ser menor que a data atual.");
            if (data >= dataEntrega)
                throw new BadRequestException("A data de início deve ser menor que a data de entrega.");

            return Task.CompletedTask;
        }
    }
}
