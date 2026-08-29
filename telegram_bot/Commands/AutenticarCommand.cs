using Telegram.Bot.Types;
using telegram_bot.DTOs.request;
using telegram_bot.DTOs.response;
using telegram_bot.Enums;
using telegram_bot.Interface;
using telegram_bot.Models;
using telegram_bot.Services;

namespace telegram_bot.Commands;

public class AutenticarCommand(
    ITelegramMensagemServiceInterface telegramService,
    ITelegramContextoServiceInterface contextoService,
    AutenticarService autenticarService,
    IFuncionarioServiceInterface funcionarioService
)
{
    private const string MensagemEmailNaoVerificado = "Email não verificado! Por favor, verifique seu email para autenticar sua conta.";
    private const string MensagemCodigo6Digitos = "Funcionário autenticado com sucesso! Por favor, verifique seu email para autenticar sua conta.";
    private const string TextoEmailNaoVerificado = "Seu e-mail ainda não foi verificado. Abra o e-mail de verificação enviado pela plataforma, clique no link de confirmação e depois volte aqui para entrar novamente.";

    public async Task Iniciar(Message mensagem)
    {
        long chatId = mensagem.Chat.Id;
        TelegramContextoUsuarioModel contexto = await contextoService.ObterOuCriar(chatId);

        contexto.Email = null;
        contexto.UsuarioId = null;
        contexto.AuthCookieHeader = null;
        contexto.EstadoAutenticacao = EstadoAutenticacaoEnums.AguardandoEmail;
        contexto.EstadoAgendamento = EstadoAgendamentoSalaEnums.Nenhum;
        contextoService.Atualizar(contexto);

        Message mensagemEmail = await telegramService.EnviarMensagemVariavelAsync(
            chatId,
            "Informe seu e-mail:"
        );

        contexto.MensagemPedindoEmail = mensagemEmail.MessageId;
        contextoService.Atualizar(contexto);
    }

    public async Task ReceberEmail(Message mensagem, TelegramContextoUsuarioModel contexto)
    {
        string email = mensagem.Text?.Trim() ?? string.Empty;

        await telegramService.DeletarMensagemAsync(mensagem.Chat.Id, mensagem.MessageId);

        if (contexto.EstadoAutenticacao != EstadoAutenticacaoEnums.AguardandoEmail || string.IsNullOrWhiteSpace(email))
        {
            await telegramService.EnviarMensagemAsync(
                contexto.ChatId,
                "Por favor, informe um e-mail válido."
            );
            return;
        }

        if (contexto.MensagemPedindoEmail.HasValue)
            await telegramService.DeletarMensagemAsync(contexto.ChatId, contexto.MensagemPedindoEmail.Value);

        contexto.Email = email;
        contexto.EstadoAutenticacao = EstadoAutenticacaoEnums.AguardandoSenha;

        contextoService.Atualizar(contexto);

        Message mensagemSenha = await telegramService.EnviarMensagemVariavelAsync(
            mensagem.Chat.Id,
            "Agora informe sua senha:"
        );

        contexto.MensagemPendindoSenha = mensagemSenha.MessageId;
        contextoService.Atualizar(contexto);
    }

    public async Task ReceberSenha(Message mensagem, TelegramContextoUsuarioModel contexto)
    {
        if (string.IsNullOrEmpty(contexto.Email) || contexto.EstadoAutenticacao != EstadoAutenticacaoEnums.AguardandoSenha)
        {
            await telegramService.EnviarMensagemAsync(
                contexto.ChatId,
                "Por favor, informe seu e-mail e senha primeiro."
            );
            return;
        }

        string senha = mensagem.Text ?? string.Empty;

        await telegramService.DeletarMensagemAsync(mensagem.Chat.Id, mensagem.MessageId);

        AutenticarRequestDto dto = new()
        {
            Name = contexto.Email ?? string.Empty,
            Password = senha
        };

        if (contexto.MensagemPendindoSenha.HasValue)
            await telegramService.DeletarMensagemAsync(contexto.ChatId, contexto.MensagemPendindoSenha.Value);


        ServiceResponse<FuncionarioRespostaDto> resultado = await autenticarService.Autenticar(dto);

        if (PrecisaValidarEmail(resultado))
        {
            await InformarEmailNaoVerificado(contexto);
            return;
        }

        if (await PararSeEmailNaoEstaVerificado(contexto, resultado))
            return;

        if (PrecisaCodigo6Digitos(resultado))
        {
            if (string.IsNullOrWhiteSpace(resultado.AuthCookieHeader))
            {
                contexto.EstadoAutenticacao = EstadoAutenticacaoEnums.EsperandoAutenticacao;
                contextoService.Atualizar(contexto);

                await telegramService.EnviarMensagemAsync(
                    mensagem.Chat.Id,
                    "O login foi aceito, mas a API não retornou os cookies necessários para validar o código de 6 dígitos."
                );

                return;
            }

            contexto.AuthCookieHeader = resultado.AuthCookieHeader;
            contexto.UsuarioId = resultado.Dados?.Id;
            contexto.Email = resultado.Dados?.Name ?? contexto.Email;
            contexto.EstadoAutenticacao = EstadoAutenticacaoEnums.AguardandoCodigo6Digitos;
            contextoService.Atualizar(contexto);

            await telegramService.EnviarMensagemAsync(
                contexto.ChatId,
                "Enviamos um código de 6 dígitos para seu e-mail. Informe o código aqui para concluir a autenticação."
            );

            return;
        }

        if (!resultado.Sucesso)
        {
            contexto.EstadoAutenticacao = EstadoAutenticacaoEnums.EsperandoAutenticacao;
            contextoService.Atualizar(contexto);

            await telegramService.EnviarMensagemAsync(
                mensagem.Chat.Id,
                resultado.Mensagem
            );

            return;
        }

        if (string.IsNullOrWhiteSpace(resultado.AuthCookieHeader))
        {
            contexto.EstadoAutenticacao = EstadoAutenticacaoEnums.EsperandoAutenticacao;
            contextoService.Atualizar(contexto);

            await telegramService.EnviarMensagemAsync(
                mensagem.Chat.Id,
                "A autenticação foi aceita, mas a API não retornou os cookies da sessão."
            );

            return;
        }

        if (resultado.Dados == null) { return; }

        contexto.UsuarioId = resultado.Dados.Id;
        contexto.Email = resultado.Dados.Name;
        contexto.AuthCookieHeader = resultado.AuthCookieHeader;
        contexto.EstadoAutenticacao = EstadoAutenticacaoEnums.Autenticado;
        contexto.EstadoAgendamento = EstadoAgendamentoSalaEnums.Nenhum;

        dto.Password = string.Empty;

        contextoService.Atualizar(contexto);

        await telegramService.EnviarMensagemComMenuAsync(
            mensagem.Chat.Id,
            "Autenticação realizada com sucesso ✅",
            Bot.Menus.MenuPrincipal()
        );
    }

    public async Task ReceberCodigo6Digitos(Message mensagem, TelegramContextoUsuarioModel contexto)
    {
        if (string.IsNullOrEmpty(contexto.Email) || contexto.EstadoAutenticacao != EstadoAutenticacaoEnums.AguardandoCodigo6Digitos)
        {
            await telegramService.EnviarMensagemAsync(
                contexto.ChatId,
                "Por favor, informe seu e-mail e senha primeiro."
            );
            return;
        }

        string codigo = mensagem.Text?.Trim() ?? string.Empty;

        await telegramService.DeletarMensagemAsync(mensagem.Chat.Id, mensagem.MessageId);

        if (codigo.Length != 6 || !codigo.All(char.IsDigit))
        {
            await telegramService.EnviarMensagemAsync(
                mensagem.Chat.Id,
                "Código inválido. Informe exatamente os 6 dígitos enviados para seu e-mail."
            );
            return;
        }

        ServiceResponse<FuncionarioRespostaDto> resultado = await autenticarService.AutenticarCodigo6Digitos(
            contexto.Email,
            codigo,
            contexto.AuthCookieHeader
        );

        if (!resultado.Sucesso)
        {
            contexto.EstadoAutenticacao = EstadoAutenticacaoEnums.AguardandoCodigo6Digitos;
            contextoService.Atualizar(contexto);

            await telegramService.EnviarMensagemAsync(
                mensagem.Chat.Id,
                string.IsNullOrWhiteSpace(resultado.Mensagem)
                    ? "Não foi possível validar o código. Confira os 6 dígitos e tente novamente."
                    : $"{resultado.Mensagem}\n\nInforme o código de 6 dígitos para tentar novamente."
            );

            return;
        }

        if (string.IsNullOrWhiteSpace(resultado.AuthCookieHeader))
        {
            contexto.EstadoAutenticacao = EstadoAutenticacaoEnums.EsperandoAutenticacao;
            contextoService.Atualizar(contexto);

            await telegramService.EnviarMensagemAsync(
                mensagem.Chat.Id,
                "A autenticação foi aceita, mas a API não retornou os cookies da sessão."
            );

            return;
        }

        if (resultado.Dados == null) { return; }

        contexto.UsuarioId = resultado.Dados.Id;
        contexto.Email = resultado.Dados.Name;
        contexto.AuthCookieHeader = resultado.AuthCookieHeader;
        contexto.EstadoAutenticacao = EstadoAutenticacaoEnums.Autenticado;
        contexto.EstadoAgendamento = EstadoAgendamentoSalaEnums.Nenhum;
        contextoService.Atualizar(contexto);

        await telegramService.EnviarMensagemComMenuAsync(
            mensagem.Chat.Id,
            "Autenticação realizada com sucesso ✅",
            Bot.Menus.MenuPrincipal()
        );
    }

    public async Task AguardarValidacaoEmail(Message mensagem, TelegramContextoUsuarioModel contexto)
    {
        if (mensagem.Text?.Trim() == "🔐 Entrar")
        {
            await Iniciar(mensagem);
            return;
        }

        await telegramService.EnviarMensagemComMenuAsync(
            mensagem.Chat.Id,
            "Você ainda precisa validar seu e-mail pelo link enviado. Depois de confirmar no e-mail, clique em Entrar novamente.",
            Bot.Menus.MenuAutenticar()
        );
    }

    private static bool PrecisaValidarEmail(ServiceResponse<FuncionarioRespostaDto> resultado)
    {
        return !resultado.Sucesso &&
            resultado.Mensagem.Contains(MensagemEmailNaoVerificado, StringComparison.OrdinalIgnoreCase);
    }

    private static bool PrecisaCodigo6Digitos(ServiceResponse<FuncionarioRespostaDto> resultado)
    {
        return resultado.Sucesso &&
            resultado.Mensagem.Equals(MensagemCodigo6Digitos, StringComparison.OrdinalIgnoreCase);
    }

    private async Task<bool> PararSeEmailNaoEstaVerificado(
        TelegramContextoUsuarioModel contexto,
        ServiceResponse<FuncionarioRespostaDto> resultado
    )
    {
        if (!resultado.Sucesso ||
            resultado.Dados is null ||
            string.IsNullOrWhiteSpace(resultado.AuthCookieHeader))
        {
            return false;
        }

        string emailFuncionario = resultado.Dados.Name;

        ServiceResponse<FuncionarioModel> funcionarioResponse =
            await funcionarioService.BuscarFuncionarioPorEmail(
                emailFuncionario,
                emailFuncionario,
                resultado.AuthCookieHeader
            );

        if (funcionarioResponse.Sucesso && funcionarioResponse.Dados is not null)
        {
            if (!funcionarioResponse.Dados.EmailVerified)
            {
                await InformarEmailNaoVerificado(contexto);
                return true;
            }

            return false;
        }

        contexto.AuthCookieHeader = null;
        contexto.UsuarioId = null;
        contexto.EstadoAutenticacao = EstadoAutenticacaoEnums.EsperandoAutenticacao;
        contextoService.Atualizar(contexto);

        await telegramService.EnviarMensagemAsync(
            contexto.ChatId,
            "Não foi possível verificar se seu e-mail já foi validado. Tente entrar novamente em alguns instantes."
        );

        return true;
    }

    private async Task InformarEmailNaoVerificado(TelegramContextoUsuarioModel contexto)
    {
        contexto.AuthCookieHeader = null;
        contexto.UsuarioId = null;
        contexto.EstadoAutenticacao = EstadoAutenticacaoEnums.AguardandoValidacaoEmail;
        contextoService.Atualizar(contexto);

        await telegramService.EnviarMensagemAsync(
            contexto.ChatId,
            TextoEmailNaoVerificado
        );
    }
}
