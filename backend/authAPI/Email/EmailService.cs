using authAPI.AgendamentosNotebooks;
using authAPI.AgendamentosNotebooks.Interface;
using authAPI.AgendamentosSala;
using authAPI.AgendamentosSala.Interface;
using authAPI.Funcionario.Interface;
using authAPI.FuncionarioFuncoes.Interface;
using MimeKit;

namespace authAPI.Email
{
    public class EmailService(
        IAgendamentosNotebooksRepository notebooksAgendamentosRepository,
        IFuncionarioRepositoryInterface funcionarioRepository,
        IAgendamentosRepository agendamentosRepository,
        IFuncionarioFuncoesRepositoryInterface funcionarioFuncoesRepository,
        IConfiguration configuration,
        IHostEnvironment hostEnvironment,
        ILogger<EmailService> logger
    )
    {
        public async Task EnviarEmail(List<string> emails, string assunto, string corpo)
        {
            IConfiguration emailConfiguracoes = configuration.GetSection("Email");
            string metodoEntrega = emailConfiguracoes["DeliveryMethod"] ?? "Smtp";
            string emailEndereco = emailConfiguracoes["Address"]
                ?? throw new InvalidOperationException("Configure Email:Address.");
            List<string> destinatarios = [.. emails
                .Where(email => !string.IsNullOrWhiteSpace(email))
                .Distinct(StringComparer.OrdinalIgnoreCase)];

            if (destinatarios.Count == 0)
                return;

            if (metodoEntrega.Equals("PickupDirectory", StringComparison.OrdinalIgnoreCase))
            {
                await SalvarEmailsNoDiretorio(destinatarios, emailEndereco, assunto, corpo, emailConfiguracoes);
                return;
            }

            if (!metodoEntrega.Equals("Smtp", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException(
                    "Email:DeliveryMethod deve ser 'Smtp' ou 'PickupDirectory'."
                );

            await EnviarEmailsViaSmtp(destinatarios, emailEndereco, assunto, corpo, emailConfiguracoes);
        }

        private async Task EnviarEmailsViaSmtp(
            List<string> destinatarios,
            string emailEndereco,
            string assunto,
            string corpo,
            IConfiguration emailConfiguracoes
        )
        {
            string emailServidor = emailConfiguracoes["Host"]
                ?? throw new InvalidOperationException("Configure Email:Host para envio SMTP.");
            string emailSenha = emailConfiguracoes["Password"]
                ?? throw new InvalidOperationException("Configure Email:Password para envio SMTP.");

            if (!int.TryParse(emailConfiguracoes["Port"], out int emailPorta))
                throw new InvalidOperationException("Configure Email:Port com uma porta SMTP válida.");

            using MailKit.Net.Smtp.SmtpClient smtp = new();

            await smtp.ConnectAsync(
                    emailServidor,
                    emailPorta,
                    MailKit.Security.SecureSocketOptions.StartTls
                );

            await smtp.AuthenticateAsync(emailEndereco, emailSenha);

            List<Exception> falhas = [];

            foreach (string emailDestino in destinatarios)
            {
                try
                {
                    MimeMessage mensagem = CriarMensagem(emailEndereco, emailDestino, assunto, corpo);
                    await smtp.SendAsync(mensagem);
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Erro ao enviar e-mail para {Destinatario}.", emailDestino);
                    falhas.Add(ex);
                }
            }

            await smtp.DisconnectAsync(true);

            if (falhas.Count > 0)
                throw new AggregateException($"Falha ao enviar {falhas.Count} de {destinatarios.Count} e-mails.", falhas);
        }

        private async Task SalvarEmailsNoDiretorio(
            List<string> destinatarios,
            string emailEndereco,
            string assunto,
            string corpo,
            IConfiguration emailConfiguracoes
        )
        {
            string diretorioConfigurado = emailConfiguracoes["PickupDirectory"] ?? "App_Data/emails";
            string diretorio = Path.IsPathRooted(diretorioConfigurado)
                ? diretorioConfigurado
                : Path.Combine(hostEnvironment.ContentRootPath, diretorioConfigurado);

            Directory.CreateDirectory(diretorio);

            foreach (string emailDestino in destinatarios)
            {
                MimeMessage mensagem = CriarMensagem(emailEndereco, emailDestino, assunto, corpo);
                string nomeArquivo = $"{DateTime.UtcNow:yyyyMMdd-HHmmssfff}-{Guid.NewGuid():N}.eml";
                string caminhoArquivo = Path.Combine(diretorio, nomeArquivo);

                await mensagem.WriteToAsync(caminhoArquivo);
                logger.LogInformation(
                    "E-mail de desenvolvimento salvo em {CaminhoArquivo} para {Destinatario}.",
                    caminhoArquivo,
                    emailDestino
                );
            }
        }

        private static MimeMessage CriarMensagem(
            string emailEndereco,
            string emailDestino,
            string assunto,
            string corpo
        )
        {
            MimeMessage mensagem = new();

            mensagem.From.Add(MailboxAddress.Parse(emailEndereco));
            mensagem.To.Add(MailboxAddress.Parse(emailDestino));
            mensagem.Subject = assunto;
            mensagem.Body = new TextPart("html")
            {
                Text = corpo
            };

            return mensagem;
        }

        public async Task EnviarRelatorioAgendamentosNotebookAdministradores()
        {
            List<AgendamentosNotebooksModel> agendamentosNotebooks =
                await notebooksAgendamentosRepository.BuscarAgendamentosNotebookDoDia();

            if (agendamentosNotebooks.Count == 0) return;

            List<IGrouping<string, AgendamentosNotebooksModel>> agendamentosPorFuncionario =
                [.. agendamentosNotebooks.GroupBy(a => a.FuncionarioName ?? string.Empty)];

            string corpo = CriarCorpoEmail.GerarCorpoRelatorioAgendamentosDia(agendamentosPorFuncionario);

            List<string> destinatarios = await funcionarioRepository.AdministradoresAtivos();

            await EnviarEmail(destinatarios, "Relatório de agendamentos do dia", corpo);
        }
        public async Task EnviarRelatorioAgendamentosComSuporteAudiovisual()
        {
            string roomName = configuration["Application:Reporting:AudioSupportRoomName"] ?? "Auditorium";
            string roleName = configuration["Application:Reporting:AudioSupportRoleName"] ?? "AV Support";
            List<AgendamentosModel> roomBookings =
                await agendamentosRepository.BuscarAgendamentosDiaSalaEspecifica(roomName);

            List<AgendamentosModel> audiovisualBookings = await agendamentosRepository.BuscarAgendamentosSuporteSom();

            List<AgendamentosModel> agendamentos = [.. roomBookings.Concat([.. audiovisualBookings.Where(x => x.SalaName != roomName)])];

            if (agendamentos.Count == 0) return;

            List<IGrouping<string, AgendamentosModel>> agendamentosPorFuncionario =
                [.. agendamentos.GroupBy(a => a.FuncionarioName ?? string.Empty)];

            string corpo = CriarCorpoEmail.GerarCorpoRelatorioAgendamentoSuporteAudiovisual(agendamentosPorFuncionario);

            List<string> destinatarios = await funcionarioFuncoesRepository.BuscarEmailFuncionariosPelaFuncao(roleName);

            await EnviarEmail(destinatarios, $"Relatório de agendamento do dia - {roomName}", corpo);
        }
        public async Task EnviarRelatorioAgendamentosRecursoMonitorado()
        {
            string roomName = configuration["Application:Reporting:LabRoomName"] ?? "IT Lab";
            string roleName = configuration["Application:Reporting:LabRoleName"] ?? "IT Lab";
            List<AgendamentosModel> monitoredResourceBookings =
                await agendamentosRepository.BuscarAgendamentosDiaSalaEspecifica(roomName);

            if (monitoredResourceBookings.Count == 0) return;

            List<IGrouping<string, AgendamentosModel>> agendamentosPorFuncionario =
                [.. monitoredResourceBookings.GroupBy(a => a.FuncionarioName ?? string.Empty)];

            string corpo = CriarCorpoEmail.GerarCorpoRelatorioAgendamentoRecursoMonitorado(agendamentosPorFuncionario, roomName);

            List<string> destinatarios = await funcionarioFuncoesRepository.BuscarEmailFuncionariosPelaFuncao(roleName);

            await EnviarEmail(destinatarios, $"Relatório de agendamento do dia - {roomName}", corpo);
        }
    }
}
