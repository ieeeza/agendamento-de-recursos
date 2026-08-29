using System.Globalization;
using Telegram.Bot.Types;
using telegram_bot.Bot;
using telegram_bot.DTOs.request;
using telegram_bot.DTOs.response;
using telegram_bot.Enums;
using telegram_bot.Helpers;
using telegram_bot.Interface;
using telegram_bot.Models;
using telegram_bot.Services.AgendamentosSala;
using telegram_bot.Validacoes.DomainServicesValidation;
using telegram_bot.Wrappers;

namespace telegram_bot.Commands
{
    public class AgendarNotebookCommand(
        ITelegramContextoServiceInterface telegramContextoService,
        ITelegramMensagemServiceInterface telegramMensagemService,
        INotebooksInterface notebooksService,
        IAgendamentosNotebooksServiceInterface agendamentosNotebooksService,
        ValidarEntradasAgendamentosWrapper validarEntradasAgendamentosWrapper,
        ResetContextoAgendamentosNotebooks resetContextoAgendamentosNotebooks,
        ValidateUserIsAutenticated validateUserIsAutenticated)
    {
        public async Task Iniciar(Message message)
        {
            long chatId = message.Chat.Id;
            TelegramContextoUsuarioModel contexto = await telegramContextoService.ObterOuCriar(chatId);

            bool isAutenticated = await validateUserIsAutenticated.ValidateUser(chatId, contexto);
            if (!isAutenticated) return;

            await resetContextoAgendamentosNotebooks.Reset(contexto);

            contexto.EstadoAgendamentoNotebooks = EstadoAgendamentoNotebooksEnums.AguardandoSelecaoData;
            telegramContextoService.Atualizar(contexto);


            await telegramMensagemService.EnviarMensagemAsync(
                chatId,
                "Informe a data do agendamento. Ex: dd/mm/yyyy"
            );
        }

        public async Task Rotear(Message mensagem, TelegramContextoUsuarioModel contexto)
        {
            switch (contexto.EstadoAgendamentoNotebooks)
            {
                case EstadoAgendamentoNotebooksEnums.AguardandoSelecaoData:
                    await SelecionarData(mensagem, contexto);
                    break;

                case EstadoAgendamentoNotebooksEnums.AguardandoSelecaoInicio:
                    await SelecionarHorarioInicio(mensagem, contexto);
                    break;

                case EstadoAgendamentoNotebooksEnums.AguardandoSelecaoFim:
                    await SelecionarHorarioFim(mensagem, contexto);
                    break;

                case EstadoAgendamentoNotebooksEnums.AguardandoSelecaoNotebooks:
                    await telegramMensagemService.EnviarMensagemAsync(
                        mensagem.Chat.Id,
                        "Selecione os notebooks desejados no menu anterior."
                    );
                    break;

                case EstadoAgendamentoNotebooksEnums.AguardandoDescricao:
                    await SelecionarDescricao(mensagem, contexto);
                    break;

                case EstadoAgendamentoNotebooksEnums.AguardandoConfirmarAgendamento:
                    await telegramMensagemService.EnviarMensagemAsync(
                        mensagem.Chat.Id,
                        "Confirme o agendamento no menu anterior."
                    );
                    break;

                default:
                    await telegramMensagemService.EnviarMensagemAsync(
                        mensagem.Chat.Id,
                        "Essa opção não é mais válida."
                    );
                    break;
            }
        }

        public async Task SelecionarNotebook(CallbackQuery callback)
        {
            if (callback.Message is null || callback.Data is null)
                return;

            long chatId = callback.Message.Chat.Id;
            string[] dadosCallback = callback.Data.Split(':', 2);

            if (dadosCallback.Length != 2 || string.IsNullOrWhiteSpace(dadosCallback[1]))
                return;

            TelegramContextoUsuarioModel contexto = await telegramContextoService.ObterOuCriar(chatId);
            string patrimonio = dadosCallback[1];

            if (contexto.PatrimoniosNotebooksAgendamentos.Contains(patrimonio, StringComparer.OrdinalIgnoreCase))
            {
                contexto.PatrimoniosNotebooksAgendamentos.RemoveAll(
                    patrimonioSelecionado => string.Equals(
                        patrimonioSelecionado,
                        patrimonio,
                        StringComparison.OrdinalIgnoreCase
                    )
                );
            }
            else
            {
                contexto.PatrimoniosNotebooksAgendamentos.Add(patrimonio);
            }

            contexto.EstadoAgendamentoNotebooks = EstadoAgendamentoNotebooksEnums.AguardandoSelecaoNotebooks;
            telegramContextoService.Atualizar(contexto);

            await AtualizarMenuSelecao(callback, contexto);
        }

        public async Task ConfirmarSelecaoNotebooks(CallbackQuery callback)
        {
            if (callback.Message is null)
                return;

            long chatId = callback.Message.Chat.Id;
            TelegramContextoUsuarioModel contexto = await telegramContextoService.ObterOuCriar(chatId);

            if (contexto.PatrimoniosNotebooksAgendamentos.Count == 0)
            {
                await AtualizarMenuSelecao(
                    callback,
                    contexto,
                    "Selecione pelo menos um notebook antes de confirmar."
                );
                return;
            }

            contexto.EstadoAgendamentoNotebooks = EstadoAgendamentoNotebooksEnums.AguardandoDescricao;
            telegramContextoService.Atualizar(contexto);

            await telegramMensagemService.EditarMensagemAsync(
                chatId,
                callback.Message.MessageId,
                $"Notebooks selecionados:\n{MontarListaSelecionados(contexto)} \n" +
                $"Agora informe a descrição do agendamento."
            );
        }

        public async Task LimparSelecaoNotebooks(CallbackQuery callback)
        {
            if (callback.Message is null)
                return;

            long chatId = callback.Message.Chat.Id;
            TelegramContextoUsuarioModel contexto = await telegramContextoService.ObterOuCriar(chatId);

            contexto.PatrimoniosNotebooksAgendamentos.Clear();
            contexto.EstadoAgendamentoNotebooks = EstadoAgendamentoNotebooksEnums.AguardandoSelecaoNotebooks;
            telegramContextoService.Atualizar(contexto);

            await AtualizarMenuSelecao(callback, contexto, "Seleção limpa. Escolha os notebooks que deseja agendar.");
        }

        public async Task CancelarSelecaoNotebooks(CallbackQuery callback)
        {
            if (callback.Message is null)
                return;

            long chatId = callback.Message.Chat.Id;
            TelegramContextoUsuarioModel contexto = await telegramContextoService.ObterOuCriar(chatId);

            contexto.PatrimoniosNotebooksAgendamentos.Clear();
            contexto.EstadoAgendamentoNotebooks = EstadoAgendamentoNotebooksEnums.Nenhum;
            telegramContextoService.Atualizar(contexto);

            await telegramMensagemService.EditarMensagemAsync(
                chatId,
                callback.Message.MessageId,
                "Seleção de notebooks cancelada."
            );
        }

        private async Task AtualizarMenuSelecao(CallbackQuery callback, TelegramContextoUsuarioModel contexto, string? mensagemExtra = null)
        {
            if (callback.Message is null)
                return;

            long chatId = callback.Message.Chat.Id;
            ServiceResponse<List<NotebooksResponseDto>> notebooksDisponiveis =
                await notebooksService.ObterNotebooksDisponiveis(chatId);

            if (!notebooksDisponiveis.Sucesso ||
                notebooksDisponiveis.Dados is null ||
                notebooksDisponiveis.Dados.Count == 0)
            {
                await telegramMensagemService.EditarMensagemAsync(
                    chatId,
                    callback.Message.MessageId,
                    string.IsNullOrWhiteSpace(notebooksDisponiveis.Mensagem)
                        ? "Não há notebooks disponíveis para agendamento no momento."
                        : notebooksDisponiveis.Mensagem
                );
                return;
            }

            await telegramMensagemService.EditarMensagemComMenuInlineAsync(
                chatId,
                callback.Message.MessageId,
                MontarMensagemSelecao(contexto, mensagemExtra),
                Menus.MenuNotebooks(notebooksDisponiveis.Dados, contexto.PatrimoniosNotebooksAgendamentos)
            );
        }

        private static string MontarMensagemSelecao(TelegramContextoUsuarioModel contexto, string? mensagemExtra = null)
        {
            string selecionados = contexto.PatrimoniosNotebooksAgendamentos.Count == 0
                ? "Nenhum notebook selecionado ainda."
                : $"Selecionados:\n{MontarListaSelecionados(contexto)}";

            string mensagem = $"""
                Selecione os notebooks que deseja agendar.
                Toque em um patrimônio para marcar ou desmarcar.

                {selecionados}
                """;

            if (string.IsNullOrWhiteSpace(mensagemExtra))
                return mensagem;

            return $"{mensagemExtra}\n\n{mensagem}";
        }

        private static string MontarListaSelecionados(TelegramContextoUsuarioModel contexto)
        {
            return string.Join(
                "\n",
                contexto.PatrimoniosNotebooksAgendamentos.Select(patrimonio => $"- {patrimonio}")
            );
        }

        public async Task SelecionarData(Message message, TelegramContextoUsuarioModel contexto)
        {
            if (contexto.EstadoAgendamentoNotebooks != EstadoAgendamentoNotebooksEnums.AguardandoSelecaoData)
            {
                await telegramMensagemService.EnviarMensagemAsync(
                    message.Chat.Id,
                    "Essa opção não é mais válida."
                );
                return;
            }

            if (!DateOnly.TryParseExact(message.Text, "dd/MM/yyyy",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly dataSelecionada))
            {
                await telegramMensagemService.EnviarMensagemAsync(
                    message.Chat.Id,
                    "Formato de data inválido. Por favor, informe a data no formato dd/mm/yyyy."
                );
                return;
            }

            if (dataSelecionada < DateOnly.FromDateTime(DateTime.Now))
            {
                await telegramMensagemService.EnviarMensagemAsync(
                    message.Chat.Id,
                    "A data selecionada não pode ser no passado. Por favor, escolha uma data futura."
                );
                return;
            }

            contexto.DataAgendamentosNotebooks = dataSelecionada;
            contexto.EstadoAgendamentoNotebooks = EstadoAgendamentoNotebooksEnums.AguardandoSelecaoInicio;
            telegramContextoService.Atualizar(contexto);

            await telegramMensagemService.EnviarMensagemAsync(
                message.Chat.Id,
                $"Data selecionada: {dataSelecionada:dd/MM/yyyy}\n" +
                $"Agora informe o horário de início do agendamento (HH:mm)."
            );
        }

        public async Task SelecionarHorarioInicio(Message message, TelegramContextoUsuarioModel contexto)
        {
            if (contexto.EstadoAgendamentoNotebooks != EstadoAgendamentoNotebooksEnums.AguardandoSelecaoInicio)
            {
                await telegramMensagemService.EnviarMensagemAsync(
                    message.Chat.Id,
                    "Essa opção não é mais válida."
                );
                return;
            }

            if (!TimeOnly.TryParseExact(message.Text, "HH:mm",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out TimeOnly horarioInicio))
            {
                await telegramMensagemService.EnviarMensagemAsync(
                    message.Chat.Id,
                    "Formato de horário inválido. Por favor, informe o horário no formato HH:mm."
                );
                return;
            }

            FluentValidation.Results.ValidationResult result = validarEntradasAgendamentosWrapper.ValidadorTimeOnly.Validate(horarioInicio);
            if (!result.IsValid)
            {
                await telegramMensagemService.EnviarMensagemAsync(
                    message.Chat.Id,
                    $"Horário de início inválido, por favor informe um horário válido."
                );
                return;
            }

            contexto.HoraInicioAgendamentoNotebooks = horarioInicio;
            contexto.EstadoAgendamentoNotebooks = EstadoAgendamentoNotebooksEnums.AguardandoSelecaoFim;
            telegramContextoService.Atualizar(contexto);

            await telegramMensagemService.EnviarMensagemAsync(
                message.Chat.Id,
                $"Horário de início selecionado: {horarioInicio:HH:mm}\n" +
                $"Agora informe o horário de término do agendamento (HH:mm)."
            );
        }

        public async Task SelecionarHorarioFim(Message message, TelegramContextoUsuarioModel contexto)
        {
            if (contexto.EstadoAgendamentoNotebooks != EstadoAgendamentoNotebooksEnums.AguardandoSelecaoFim)
            {
                await telegramMensagemService.EnviarMensagemAsync(
                    message.Chat.Id,
                    "Essa opção não é mais válida."
                );
                return;
            }

            if (!TimeOnly.TryParseExact(message.Text, "HH:mm",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out TimeOnly horarioFim))
            {
                await telegramMensagemService.EnviarMensagemAsync(
                    message.Chat.Id,
                    "Formato de horário inválido. Por favor, informe o horário no formato HH:mm."
                );
                return;
            }

            FluentValidation.Results.ValidationResult result = validarEntradasAgendamentosWrapper.ValidadorTimeOnly.Validate(horarioFim);
            if (!result.IsValid)
            {
                await telegramMensagemService.EnviarMensagemAsync(
                    message.Chat.Id,
                    $"Horário de término inválido, por favor informe um horário válido."
                );
                return;
            }

            if (horarioFim <= contexto.HoraInicioAgendamentoNotebooks)
            {
                await telegramMensagemService.EnviarMensagemAsync(
                    message.Chat.Id,
                    "O horário de término deve ser posterior ao horário de início. Por favor, informe um horário válido."
                );
                return;
            }

            ServiceResponse<List<NotebooksResponseDto>> notebooksDisponiveis = await notebooksService.ObterNotebooksDisponiveisAgendamentosDia(
                message.Chat.Id,
                contexto.DataAgendamentosNotebooks,
                contexto.HoraInicioAgendamentoNotebooks,
                horarioFim
            );

            if (!notebooksDisponiveis.Sucesso || notebooksDisponiveis.Dados == null || notebooksDisponiveis.Dados.Count == 0)
            {
                await telegramMensagemService.EnviarMensagemAsync(
                    message.Chat.Id,
                    "Não há notebooks disponíveis para o horário selecionado."
                );
                return;
            }

            contexto.HoraFimAgendamentoNotebooks = horarioFim;
            contexto.EstadoAgendamentoNotebooks = EstadoAgendamentoNotebooksEnums.AguardandoSelecaoNotebooks;
            telegramContextoService.Atualizar(contexto);

            await telegramMensagemService.EnviarMensagemComMenuInlineAsync(
                message.Chat.Id,
                MontarMensagemSelecao(contexto),
                Menus.MenuNotebooks(notebooksDisponiveis.Dados, contexto.PatrimoniosNotebooksAgendamentos)
            );
        }

        public async Task SelecionarDescricao(Message message, TelegramContextoUsuarioModel contexto)
        {
            if (string.IsNullOrEmpty(message.Text))
            {
                await telegramMensagemService.EnviarMensagemAsync(
                    message.Chat.Id,
                    "Descrição do agendamento inválida. Por favor, informe uma descrição com no mínimo 10 caracteres."
                );
                return;
            }

            if (contexto.EstadoAgendamentoNotebooks != EstadoAgendamentoNotebooksEnums.AguardandoDescricao)
            {
                await telegramMensagemService.EnviarMensagemAsync(
                    message.Chat.Id,
                    "Essa opção não é mais válida."
                );
                return;
            }

            string descricao = message.Text.Trim();

            FluentValidation.Results.ValidationResult result = validarEntradasAgendamentosWrapper.ValidadorString.Validate(descricao);
            if (!result.IsValid)
            {
                await telegramMensagemService.EnviarMensagemAsync(
                    message.Chat.Id,
                    $"Descrição inválida, por favor informe uma descrição válida."
                );
                return;
            }

            contexto.DescricaoAgendamentoNotebooks = descricao;
            contexto.EstadoAgendamentoNotebooks = EstadoAgendamentoNotebooksEnums.AguardandoConfirmarAgendamento;
            telegramContextoService.Atualizar(contexto);

            string resumoAgendamento =
                $"Resumo do agendamento:\n" +
                $"Notebooks: {string.Join(", ", contexto.PatrimoniosNotebooksAgendamentos)}\n" +
                $"Data: {contexto.DataAgendamentosNotebooks:dd/MM/yyyy}\n" +
                $"Horário: {contexto.HoraInicioAgendamentoNotebooks:HH:mm} - {contexto.HoraFimAgendamentoNotebooks:HH:mm}\n" +
                $"Descrição: {contexto.DescricaoAgendamentoNotebooks}\n\n" +
                $"Clique em 'Confirmar' para finalizar o agendamento.";

            await telegramMensagemService.EnviarMensagemComMenuInlineAsync(
                message.Chat.Id,
                resumoAgendamento,
                Menus.ConfirmarAgendamentoNotebook([true, false])
             );
        }
   
        public async Task LidarAgendamentoNotebooks(CallbackQuery callback)
        {
            if (callback.Message is null || callback.Data is null)
                return;

            long chatId = callback.Message.Chat.Id;
            TelegramContextoUsuarioModel contexto = await telegramContextoService.ObterOuCriar(chatId);

            if (contexto.EstadoAgendamentoNotebooks != EstadoAgendamentoNotebooksEnums.AguardandoConfirmarAgendamento)
            {
                await telegramMensagemService.EnviarMensagemAsync(
                    chatId,
                    "Essa etapa de confirmação de agendamento não está mais ativa."
                );
                return;

            }

            if (!bool.TryParse(callback.Data.Split(":")[1], out bool confirmarAgendamento))
            {
                await telegramMensagemService.EnviarMensagemAsync(
                    chatId,
                    "Opção de confirmação de agendamento inválida. Por favor, selecione 'confirmar' ou 'cancelar'."
                );
                return;
            }

            if (contexto.Email is null)
                return;

            if (confirmarAgendamento)
            {
                List<AgendamentosNotebooksRequestDto> agendamentos = [];

                foreach(string patrimonio in contexto.PatrimoniosNotebooksAgendamentos)
                {
                    agendamentos.Add(new AgendamentosNotebooksRequestDto
                    {
                        NotebookPatrimonio = patrimonio,
                        FuncionarioName = contexto.Email,
                        Data = contexto.DataAgendamentosNotebooks,
                        Descricao = contexto.DescricaoAgendamentoNotebooks,
                        HorarioInicio = contexto.HoraInicioAgendamentoNotebooks.ToTimeSpan(),
                        HorarioTermino = contexto.HoraFimAgendamentoNotebooks.ToTimeSpan(),
                        Ativo = true,
                        DiaTodo = false
                    });
                }

                ServiceResponse<List<AgendamentosNotebooksResponseDto>> resposta =
                    await agendamentosNotebooksService.CriarAgendamentosNotebooks(chatId, agendamentos);

                if (resposta.Sucesso && resposta.Dados is not null)
                {
                    await telegramMensagemService.EnviarMensagemAsync(
                        chatId,
                        resposta.Mensagem
                    );
                }
                else
                {
                    await telegramMensagemService.EnviarMensagemAsync(
                        chatId,
                        string.IsNullOrWhiteSpace(resposta.Mensagem)
                            ? "Houve um erro ao confirmar o agendamento. Por favor, tente novamente mais tarde."
                            : resposta.Mensagem
                    );
                }
            }
            else
            {
                await telegramMensagemService.EnviarMensagemAsync(
                    chatId,
                    "Agendamento cancelado."
                );
            }

            await resetContextoAgendamentosNotebooks.Reset(contexto);
        }
        
    }
}
