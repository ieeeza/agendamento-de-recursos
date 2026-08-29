using System.Globalization;
using Telegram.Bot.Types;
using telegram_bot.Bot;
using telegram_bot.DTOs.request;
using telegram_bot.DTOs.response;
using telegram_bot.Enums;
using telegram_bot.Interface;
using telegram_bot.Models;
using telegram_bot.Wrappers;

namespace telegram_bot.Commands
{
    public class AgendarSalaCommand(
        ITelegramContextoServiceInterface telegramContextoService,
        ITelegramMensagemServiceInterface telegramMensagemService,
        ISalaServiceInterface salaService,
        IAgendamentosSalaInterface agendamentosSalaService,
        ValidarEntradasAgendamentosWrapper validarEntradasAgendamentosWrapper
    )
    {
        public async Task Iniciar(Message message)
        {
            long chatId = message.Chat.Id;
            TelegramContextoUsuarioModel contexto = await telegramContextoService.ObterOuCriar(chatId);

            if (contexto.EstadoAutenticacao != EstadoAutenticacaoEnums.Autenticado)
            {
                await telegramMensagemService.EnviarMensagemAsync(chatId, "Você precisa estar autenticado para agendar uma sala.");
                return;
            }

            ServiceResponse<List<SalaResponseDto>> resposta =
                await salaService.ListarSalasAsync(chatId);

            if (!resposta.Sucesso || resposta.Dados is null || resposta.Dados.Count == 0)
            {
                await telegramMensagemService.EnviarMensagemAsync(
                    chatId,
                    string.IsNullOrWhiteSpace(resposta.Mensagem)
                        ? "Nenhuma sala está disponível no momento."
                        : resposta.Mensagem
                );
                return;
            }

            contexto.SalaNomeSelecionadaAgendamento = string.Empty;
            contexto.EstadoAgendamento = EstadoAgendamentoSalaEnums.AguardandoSelecaoSala;
            telegramContextoService.Atualizar(contexto);

            Message messageResponse = await telegramMensagemService.EnviarMensagemComMenuInlineVariavelAsync(
                chatId,
                "Escolha uma sala:",
                Menus.MenuSalas(resposta.Dados)
            );

            contexto.MessageIdsToDeleteSession.Add(messageResponse.MessageId);
            telegramContextoService.Atualizar(contexto);
        }

        public async Task Rotear(Message mensagem, TelegramContextoUsuarioModel contexto)
        {
            switch (contexto.EstadoAgendamento)
            {
                case EstadoAgendamentoSalaEnums.AguardandoSelecaoSala:
                    await telegramMensagemService.EnviarMensagemAsync(
                        mensagem.Chat.Id,
                        "Escolha uma sala usando os botões da mensagem anterior."
                    );
                    return;

                case EstadoAgendamentoSalaEnums.AguardandoSelecaoData:
                    await SelecionarData(mensagem, contexto);
                    return;

                case EstadoAgendamentoSalaEnums.AguardandoSelecaoInicio:
                    await SelecionarHorarioInicio(mensagem, contexto);
                    return;

                case EstadoAgendamentoSalaEnums.AguardandoSelecaoFim:
                    await SelecionarHorarioFim(mensagem, contexto);
                    return;

                case EstadoAgendamentoSalaEnums.AguardandoSelecaoSuporteSom:
                    await telegramMensagemService.EnviarMensagemAsync(
                        mensagem.Chat.Id,
                        "Escolha uma opção usando os botões da mensagem anterior."
                    );
                    return;

                case EstadoAgendamentoSalaEnums.AguardandoDescricao:
                    await SelecionarDescricao(mensagem, contexto);
                    return;

                case EstadoAgendamentoSalaEnums.AguardandoConfirmarAgendamento:
                    await telegramMensagemService.EnviarMensagemAsync(
                        mensagem.Chat.Id,
                        "Escolha uma opção usando os botões da mensagem anterior."
                    );
                    return;

                default:
                    contexto.EstadoAgendamento = EstadoAgendamentoSalaEnums.Nenhum;
                    telegramContextoService.Atualizar(contexto);

                    await telegramMensagemService.EnviarMensagemAsync(
                        mensagem.Chat.Id,
                        "Fluxo de agendamento reiniciado. Use o menu para começar novamente."
                    );
                    return;
            }
        }

        public async Task SelecionarSala(CallbackQuery callback)
        {
            if (callback.Message is null || callback.Data is null)
                return;

            long chatId = callback.Message.Chat.Id;

            TelegramContextoUsuarioModel contexto = await telegramContextoService.ObterOuCriar(chatId);

            if (contexto.EstadoAgendamento != EstadoAgendamentoSalaEnums.AguardandoSelecaoSala)
            {
                await telegramMensagemService.EnviarMensagemAsync(
                    chatId,
                    "Essa seleção de sala não está mais ativa."
                );
                return;
            }

            contexto.SalaNomeSelecionadaAgendamento = callback.Data.Split(":")[1];
            contexto.EstadoAgendamento = EstadoAgendamentoSalaEnums.AguardandoSelecaoData;
            telegramContextoService.Atualizar(contexto);

            await telegramMensagemService.EnviarMensagemAsync(
                chatId,
                $"Sala selecionada: {contexto.SalaNomeSelecionadaAgendamento}. \n" +
                $"Agora, por favor, informe a data do agendamento. Ex: dd/mm/yyyy"
            );
        }

        public async Task SelecionarData(Message message, TelegramContextoUsuarioModel contexto)
        {
            if (contexto.EstadoAgendamento != EstadoAgendamentoSalaEnums.AguardandoSelecaoData)
            {
                await telegramMensagemService.EnviarMensagemAsync(
                    message.Chat.Id,
                    "Essa etapa de seleção de data não está mais ativa."
                );
                return;
            }

            if (!DateOnly.TryParseExact(message.Text, "dd/MM/yyyy",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly data))
            {
                await telegramMensagemService.EnviarMensagemAsync(
                    message.Chat.Id,
                    "Data inválida. Por favor, informe a data no formato dd/mm/yyyy."
                );
                return;
            }

            FluentValidation.Results.ValidationResult resultadoValidacao =
                validarEntradasAgendamentosWrapper.ValidadorDateOnly.Validate(data);

            if (!resultadoValidacao.IsValid)
            {
                await telegramMensagemService.EnviarMensagemAsync(
                    message.Chat.Id,
                    "Data inválida. Por favor, informe a data no formato dd/mm/yyyy."
                );
                return;
            }

            contexto.DataAgendamentoSala = data;
            contexto.EstadoAgendamento = EstadoAgendamentoSalaEnums.AguardandoSelecaoInicio;
            telegramContextoService.Atualizar(contexto);

            await telegramMensagemService.EnviarMensagemAsync(
                message.Chat.Id,
                $"data selecionada: {contexto.DataAgendamentoSala}. \n" +
                $"Agora, por favor, informe o horário de início do agendamento. Ex: hh:mm"
            );
        }

        public async Task SelecionarHorarioInicio(Message message, TelegramContextoUsuarioModel contexto)
        {
            if (contexto.EstadoAgendamento != EstadoAgendamentoSalaEnums.AguardandoSelecaoInicio)
            {
                await telegramMensagemService.EnviarMensagemAsync(
                    message.Chat.Id,
                    "Essa etapa de seleção de horário de início não está mais ativa."
                );
                return;
            }

            if (!TimeOnly.TryParseExact(message.Text, "HH:mm",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out TimeOnly horarioInicio))
            {
                await telegramMensagemService.EnviarMensagemAsync(
                    message.Chat.Id,
                    "Horário de início inválido. Por favor, informe o horário no formato hh:mm."
                );
                return;
            }

            FluentValidation.Results.ValidationResult resultadoValidacao =
                validarEntradasAgendamentosWrapper.ValidadorTimeOnly.Validate(horarioInicio);

            if (!resultadoValidacao.IsValid)
            {
                await telegramMensagemService.EnviarMensagemAsync(
                    message.Chat.Id,
                    "Horário de início inválido. Por favor, informe o horário no formato hh:mm."
                );
                return;
            }

            contexto.HoraInicioAgendamentoSala = horarioInicio;
            contexto.EstadoAgendamento = EstadoAgendamentoSalaEnums.AguardandoSelecaoFim;
            telegramContextoService.Atualizar(contexto);

            await telegramMensagemService.EnviarMensagemAsync(
                message.Chat.Id,
                $"horário de início selecionado: {contexto.HoraInicioAgendamentoSala}. \n" +
                $"Agora, por favor, informe o horário de fim do agendamento. Ex: hh:mm"
            );
        }

        public async Task SelecionarHorarioFim(Message message, TelegramContextoUsuarioModel contexto)
        {
            if (contexto.EstadoAgendamento != EstadoAgendamentoSalaEnums.AguardandoSelecaoFim)
            {
                await telegramMensagemService.EnviarMensagemAsync(
                    message.Chat.Id,
                    "Essa etapa de seleção de horário de fim não está mais ativa."
                );
                return;
            }

            if (!TimeOnly.TryParseExact(message.Text, "HH:mm",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out TimeOnly horarioFim))
            {
                await telegramMensagemService.EnviarMensagemAsync(
                    message.Chat.Id,
                    "Horário de fim inválido. Por favor, informe o horário no formato hh:mm."
                );
                return;
            }

            FluentValidation.Results.ValidationResult resultadoValidacao =
                validarEntradasAgendamentosWrapper.ValidadorTimeOnly.Validate(horarioFim);

            if (!resultadoValidacao.IsValid)
            {
                await telegramMensagemService.EnviarMensagemAsync(
                    message.Chat.Id,
                    "Horário de fim inválido. Por favor, informe o horário no formato hh:mm."
                );
                return;
            }

            if (horarioFim <= contexto.HoraInicioAgendamentoSala)
            {
                await telegramMensagemService.EnviarMensagemAsync(
                    message.Chat.Id,
                    "O horário de fim deve ser posterior ao horário de início. Por favor, informe um horário de fim válido."
                );
                return;
            }

            contexto.HoraFimAgendamentoSala = horarioFim;
            contexto.EstadoAgendamento = EstadoAgendamentoSalaEnums.AguardandoSelecaoSuporteSom;
            telegramContextoService.Atualizar(contexto);

            await telegramMensagemService.EnviarMensagemComMenuInlineAsync(
                message.Chat.Id,
                $"horário de fim selecionado: {contexto.HoraFimAgendamentoSala}. \n" +
                $"Agora, por favor, informe se será necessário suporte para som. Selecione 'sim' ou 'não'.",
                Menus.SuporteSom([true, false])
            );
        }

        public async Task SelecionarSuporteSom(CallbackQuery callback)
        {
            if (callback.Message is null || callback.Data is null)
                return;

            long chatId = callback.Message.Chat.Id;

            TelegramContextoUsuarioModel contexto = await telegramContextoService.ObterOuCriar(chatId);

            if (contexto.EstadoAgendamento != EstadoAgendamentoSalaEnums.AguardandoSelecaoSuporteSom)
            {
                await telegramMensagemService.EnviarMensagemAsync(
                    chatId,
                    "Essa etapa de seleção de suporte para som não está mais ativa."
                );
                return;
            }

            if (!bool.TryParse(callback.Data.Split(":")[1], out bool suporteSom))
            {
                await telegramMensagemService.EnviarMensagemAsync(
                    chatId,
                    "Opção de suporte para som inválida. Por favor, selecione 'sim' ou 'não'."
                );
                return;
            }

            contexto.SuporteSomAgendamentoSala = suporteSom;
            contexto.EstadoAgendamento = EstadoAgendamentoSalaEnums.AguardandoDescricao;
            telegramContextoService.Atualizar(contexto);

            await telegramMensagemService.EnviarMensagemAsync(
                chatId,
                $"Nessecidade de suporte para som selecionado: {(contexto.SuporteSomAgendamentoSala ? "sim" : "não")}. \n" +
                $"Agora, por favor, informe a descrição do agendamento. Obs: Mínimo 10 caracteres."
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

            if (contexto.EstadoAgendamento != EstadoAgendamentoSalaEnums.AguardandoDescricao)
            {
                await telegramMensagemService.EnviarMensagemAsync(
                    message.Chat.Id,
                    "Essa etapa de seleção de descrição não está mais ativa."
                );
                return;
            }


            string descricao = message.Text.Trim();

            FluentValidation.Results.ValidationResult resultadoValidacao =
                validarEntradasAgendamentosWrapper.ValidadorString.Validate(descricao);

            if (!resultadoValidacao.IsValid)
            {
                await telegramMensagemService.EnviarMensagemAsync(
                    message.Chat.Id,
                    "Descrição inválida. Por favor, informe uma descrição com no mínimo 10 caracteres."
                );
                return;
            }

            contexto.DescricaoAgendamentoSala = descricao;
            contexto.EstadoAgendamento = EstadoAgendamentoSalaEnums.AguardandoConfirmarAgendamento;
            telegramContextoService.Atualizar(contexto);

            string resumoAgendamento =
                $"Resumo do agendamento:\n" +
                $"Sala: {contexto.SalaNomeSelecionadaAgendamento}\n" +
                $"Data: {contexto.DataAgendamentoSala:dd/MM/yyyy}\n" +
                $"Horário: {contexto.HoraInicioAgendamentoSala:hh\\:mm} - {contexto.HoraFimAgendamentoSala:hh\\:mm}\n" +
                $"Suporte para som: {(contexto.SuporteSomAgendamentoSala ? "sim" : "não")}\n" +
                $"Descrição: {contexto.DescricaoAgendamentoSala}\n\n" +
                $"Por favor, confirme o agendamento selecionando 'confirmar' ou 'cancelar'.";

            await telegramMensagemService.EnviarMensagemComMenuInlineAsync(
                message.Chat.Id,
                resumoAgendamento,
                Menus.ConfirmarAgendamentoSala([true, false])
            );
        }

        public async Task LidarAgendamentoSala(CallbackQuery callback)
        {
            if (callback.Message is null || callback.Data is null)
                return;

            long chatId = callback.Message.Chat.Id;
            TelegramContextoUsuarioModel contexto = await telegramContextoService.ObterOuCriar(chatId);

            if (contexto.EstadoAgendamento != EstadoAgendamentoSalaEnums.AguardandoConfirmarAgendamento)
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
                ServiceResponse<CriarAgendamentoSalaResponseDto> resposta = await agendamentosSalaService.CriarAgendamento(chatId, new AgendamentoSalaRequestDto
                {
                    SalaName = contexto.SalaNomeSelecionadaAgendamento,
                    FuncionarioName = contexto.Email,
                    Data = contexto.DataAgendamentoSala,
                    Descricao = contexto.DescricaoAgendamentoSala,
                    HorarioInicio = contexto.HoraInicioAgendamentoSala.ToTimeSpan(),
                    HorarioTermino = contexto.HoraFimAgendamentoSala.ToTimeSpan(),
                    Som = contexto.SuporteSomAgendamentoSala,
                    Ativo = true
                });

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

            contexto.EstadoAgendamento = 0;

            contexto.SalaNomeSelecionadaAgendamento = string.Empty;
            contexto.SuporteSomAgendamentoSala = false;
            contexto.DescricaoAgendamentoSala = string.Empty;

            telegramContextoService.Atualizar(contexto);
        }
    }
}
