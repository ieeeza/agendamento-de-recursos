using authAPI.AgendamentosDispositivosDiversos;
using authAPI.AgendamentosDispositivosDiversos.Interface;
using authAPI.DispositivosDiversos.Dtos.request;
using authAPI.DispositivosDiversos.Interface;
using authAPI.Email;
using authAPI.Exceptions;
using authAPI.Models;
using FluentValidation;
using authAPI.Security;

namespace authAPI.DispositivosDiversos
{
    public class DispositivosDiversosService(
        IDispositivosDiversosRepositoryInterface dispositivosDiversosRepository,
        IAgendamentosDispositivosDiversosRepository agendamentosDispositivosDiversosRepository,
        EmailService emailService,
        IValidator<CreateDispositivoDiversoRequestDto> validator,
        IValidator<UpdateDispositivosDiversosRequestDto> updateValidator,
        CurrentUserService currentUserService
        ) : IDispositivosDiversosInterface
    {
        private readonly DateOnly hoje = DateOnly.FromDateTime(DateTime.Now);
        private readonly TimeOnly horarioMinimo = new(6, 0);
        private readonly TimeOnly horarioMaximo = new(23, 0);

        public async Task<ServiceResponse<DispositivosDiversosModel>> CreateDispositivoDiversoAsync(CreateDispositivoDiversoRequestDto dispositivo)
        {
            await currentUserService.EnsureAdmin();

            if (dispositivo == null)
                throw new BadRequestException("O dispositivo não pode ser nulo.");

            FluentValidation.Results.ValidationResult validationResult = await validator.ValidateAsync(dispositivo);

            if (!validationResult.IsValid)
                throw new BadRequestException($"{string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage))}");

            if (await dispositivosDiversosRepository.ChecaSePatrimonioExisteAsync(dispositivo.Patrimonio))
                throw new ConflictException("Já existe um dispositivo cadastrado com esse patrimônio.");

            DispositivosDiversosModel newDispositivo = new()
            {
                Patrimonio = dispositivo.Patrimonio,
                Nome = dispositivo.Nome,
                Tipo = dispositivo.Tipo,
                Descricao = dispositivo.Descricao,
                Ativo = dispositivo.Ativo
            };

            await dispositivosDiversosRepository.CreateDispositivoDiversoAsync(newDispositivo);

            return new ServiceResponse<DispositivosDiversosModel>
            {
                Dados = newDispositivo,
                Mensagem = "Dispositivo criado com sucesso.",
                Sucesso = true,
            };
        }

        public async Task<ServiceResponse<bool>> DeleteDispositivoDiversoByIdAsync(int id)
        {
            await currentUserService.EnsureAdmin();

            if (id <= 0)
                throw new BadRequestException("ID inválido.");

            DispositivosDiversosModel? dispositivo = await dispositivosDiversosRepository.GetDispositivoDiversoByIdAsync(id)
                ?? throw new NotFoundException("Dispositivo não encontrado.");

            await InativarAgendamentosDoDispositivo(dispositivo.Patrimonio);
            await dispositivosDiversosRepository.InativarDispositivoDiversoAsync(dispositivo);

            return new ServiceResponse<bool>
            {
                Dados = true,
                Mensagem = "Dispositivo desativado com sucesso.",
                Sucesso = true,
            };
        }

        public async Task<ServiceResponse<DispositivosDiversosModel>> GetDispositivoDiversoByIdAsync(int id)
        {
            if (id <= 0)
                throw new BadRequestException("ID inválido.");

            DispositivosDiversosModel? dispositivo = await dispositivosDiversosRepository.GetDispositivoDiversoByIdAsync(id);

            return new ServiceResponse<DispositivosDiversosModel>
            {
                Dados = dispositivo,
                Mensagem = dispositivo != null ? "Dispositivo encontrado." : "Dispositivo não encontrado.",
                Sucesso = dispositivo != null
            };
        }

        public async Task<ServiceResponse<List<DispositivosDiversosModel>>> ListDispositivosDiversosAsync()
        {
            List<DispositivosDiversosModel> dispositivos = await dispositivosDiversosRepository.GetAllDispositivosDiversosAsync()
                ?? [];

            return new ServiceResponse<List<DispositivosDiversosModel>>
            {
                Dados = dispositivos,
                Mensagem = "Dispositivos diversos listados com sucesso.",
                Sucesso = true,
            };
        }

        public async Task<ServiceResponse<List<DispositivosDiversosModel>>> BuscarDispositivosDiversosDisponiveisAsync(DateOnly data, TimeOnly horarioInicio, TimeOnly horarioFim)
        {
            ValidarEntradaDisponibilidade(data, horarioInicio, horarioFim);

            List<string> patrimoniosIndisponiveis = await agendamentosDispositivosDiversosRepository.BuscarPatrimoniosIndisponiveis(data, horarioInicio, horarioFim);
            List<DispositivosDiversosModel> dispositivosDisponiveis =
                await dispositivosDiversosRepository.GetDispositivosDiversosDisponiveisAsync(patrimoniosIndisponiveis);

            return new ServiceResponse<List<DispositivosDiversosModel>>
            {
                Dados = dispositivosDisponiveis,
                Mensagem = "Dispositivos disponíveis listados com sucesso.",
                Sucesso = true,
            };
        }

        public async Task<ServiceResponse<DispositivosDiversosModel>> UpdateDispositivoDiversoByIdAsync(int id, UpdateDispositivosDiversosRequestDto dispositivo)
        {
            await currentUserService.EnsureAdmin();

            if (id <= 0)
                throw new BadRequestException("ID inválido.");

            if (dispositivo == null)
                throw new BadRequestException("O dispositivo não pode ser nulo.");

            DispositivosDiversosModel? dispositivoExistente = await dispositivosDiversosRepository.GetDispositivoDiversoByIdAsync(id)
                ?? throw new NotFoundException("Dispositivo não encontrado.");

            FluentValidation.Results.ValidationResult validationResult = await updateValidator.ValidateAsync(dispositivo);

            if (!validationResult.IsValid)
                throw new BadRequestException($"{string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage))}");

            if (await dispositivosDiversosRepository.ChecaSePatrimonioExisteAsync(dispositivo.Patrimonio, id))
                throw new ConflictException("Já existe outro dispositivo cadastrado com esse patrimônio.");

            string patrimonioAnterior = dispositivoExistente.Patrimonio;

            dispositivoExistente.Patrimonio = dispositivo.Patrimonio;
            dispositivoExistente.Nome = dispositivo.Nome;
            dispositivoExistente.Tipo = dispositivo.Tipo;
            dispositivoExistente.Descricao = dispositivo.Descricao;
            dispositivoExistente.Ativo = dispositivo.Ativo;
            dispositivoExistente.DataAlteracao = DateTime.UtcNow;

            await dispositivosDiversosRepository.UpdateDispositivoDiversoAsync(dispositivoExistente);

            if (!dispositivoExistente.Ativo)
                await InativarAgendamentosDoDispositivo(patrimonioAnterior);

            return new ServiceResponse<DispositivosDiversosModel>
            {
                Dados = dispositivoExistente,
                Mensagem = "Dispositivo atualizado com sucesso.",
                Sucesso = true,
            };
        }

        private void ValidarEntradaDisponibilidade(DateOnly data, TimeOnly horarioInicio, TimeOnly horarioFim)
        {
            if (data < hoje)
                throw new BadRequestException("A data do agendamento não pode ser menor que a data atual.");

            if (horarioInicio >= horarioFim)
                throw new BadRequestException("O horário de início deve ser menor que o horário de fim.");

            if (horarioInicio < horarioMinimo || horarioFim > horarioMaximo)
                throw new BadRequestException($"O agendamento deve estar entre {horarioMinimo:HH\\:mm} e {horarioMaximo:HH\\:mm}.");
        }

        private async Task InativarAgendamentosDoDispositivo(string patrimonio)
        {
            List<AgendamentosDispositivosDiversosModel> agendamentosDispositivo =
                await agendamentosDispositivosDiversosRepository.BuscarAgendamentosDispositivosDiversosPorPatrimonio(patrimonio);

            if (agendamentosDispositivo.Count == 0) return;

            await agendamentosDispositivosDiversosRepository.InativarAgendamentos(agendamentosDispositivo);

            List<string> funcionarios = [.. agendamentosDispositivo.Select(x => x.EmailFuncionario).Distinct()];

            foreach (string funcionario in funcionarios)
            {
                List<AgendamentosDispositivosDiversosModel> agendamentosFuncionario =
                    [.. agendamentosDispositivo.Where(x => x.EmailFuncionario == funcionario)];

                await emailService.EnviarEmail(
                    [funcionario],
                    "Cancelamento por desativação",
                    CriarCorpoEmail.GerarCorpoCancelamentoPorDesativacaoAgendamentoDispositivosDiversos(agendamentosFuncionario)
                );
            }
        }
    }
}
