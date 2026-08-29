using authAPI.AgendamentosDispositivosDiversos;
using authAPI.AgendamentosNotebooks;
using authAPI.AgendamentosSala;
using authAPI.Configuration;
using System.Text;

namespace authAPI.Email
{
    public static class CriarCorpoEmail
    {
        private const string NomeSistema = ApplicationBranding.Name;
        private const string CorAzul = "#2563eb";
        private const string CorAzulEscuro = "#1e40af";
        private const string CorAzulClaro = "#eff6ff";
        private const string BordaAzul = "#bfdbfe";
        private const string CorVermelha = "#dc2626";
        private const string CorVermelhaEscura = "#991b1b";
        private const string CorVermelhaClara = "#fef2f2";
        private const string BordaVermelha = "#fecaca";
        private const string CorTexto = "#374151";
        private const string CorTitulo = "#111827";
        private const string CorMuted = "#6b7280";
        private const string CorBorda = "#e5e7eb";
        private const string CorFundo = "#f3f4f6";

        private enum TipoEmail
        {
            Informativo,
            Cancelamento
        }

        private static string CorPrincipal(TipoEmail tipo) => tipo == TipoEmail.Cancelamento ? CorVermelha : CorAzul;
        private static string CorEscura(TipoEmail tipo) => tipo == TipoEmail.Cancelamento ? CorVermelhaEscura : CorAzulEscuro;
        private static string CorClara(TipoEmail tipo) => tipo == TipoEmail.Cancelamento ? CorVermelhaClara : CorAzulClaro;
        private static string CorBordaSuave(TipoEmail tipo) => tipo == TipoEmail.Cancelamento ? BordaVermelha : BordaAzul;

        private static string Texto(string? valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
                return "-";

            return System.Net.WebUtility.HtmlEncode(valor.Trim());
        }

        private static string FormatarData(DateOnly data) => data.ToString("dd/MM/yyyy");
        private static string FormatarData(DateOnly? data) => data.HasValue ? data.Value.ToString("dd/MM/yyyy") : "-";
        private static string FormatarHora(TimeSpan? horario) => horario.HasValue ? horario.Value.ToString(@"hh\:mm") : "-";
        private static string FormatarHora(TimeOnly horario) => horario.ToString("HH:mm");

        private static string CriarLayout(string titulo, string subtitulo, string conteudo, TipoEmail tipo = TipoEmail.Informativo, int larguraMaxima = 760)
        {
            string corPrincipal = CorPrincipal(tipo);
            string subtituloHeader = tipo == TipoEmail.Cancelamento ? "#fee2e2" : "#dbeafe";

            return $@"
            <!DOCTYPE html>
            <html lang='pt-BR'>
            <head>
                <meta charset='UTF-8'>
                <meta name='viewport' content='width=device-width, initial-scale=1.0'>
                <title>{Texto(titulo)}</title>
            </head>
            <body style='margin:0; padding:0; background-color:{CorFundo}; font-family:Arial, Helvetica, sans-serif;'>
                <table width='100%' cellpadding='0' cellspacing='0' border='0' style='background-color:{CorFundo}; padding:30px 12px;'>
                    <tr>
                        <td align='center'>
                            <table width='100%' cellpadding='0' cellspacing='0' border='0' style='max-width:{larguraMaxima}px; background-color:#ffffff; border-radius:16px; overflow:hidden; border:1px solid {CorBorda}; box-shadow:0 8px 24px rgba(15, 23, 42, 0.08);'>
                                <tr>
                                    <td style='background-color:{corPrincipal}; padding:28px 32px; text-align:center;'>
                                        <h1 style='margin:0; color:#ffffff; font-size:24px; line-height:1.25; font-weight:700;'>
                                            {NomeSistema}
                                        </h1>
                                        <p style='margin:8px 0 0; color:{subtituloHeader}; font-size:14px; line-height:1.5;'>
                                            {Texto(subtitulo)}
                                        </p>
                                    </td>
                                </tr>

                                <tr>
                                    <td style='padding:32px;'>
                                        {conteudo}
                                    </td>
                                </tr>

                                <tr>
                                    <td style='background-color:#f9fafb; padding:18px 32px; text-align:center; border-top:1px solid {CorBorda};'>
                                        <p style='margin:0; color:{CorMuted}; font-size:12px; line-height:1.5;'>
                                            © {DateTime.Now.Year} {NomeSistema}<br/>
                                            Este é um e-mail automático. Por favor, não responda esta mensagem.
                                        </p>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </body>
            </html>";
        }

        private static string TituloConteudo(string titulo, string? descricao = null)
        {
            string paragrafo = string.IsNullOrWhiteSpace(descricao)
                ? string.Empty
                : $@"<p style='margin:0 0 22px; color:{CorTexto}; font-size:15px; line-height:1.6;'>{Texto(descricao)}</p>";

            return $@"
                <h2 style='margin:0 0 12px; color:{CorTitulo}; font-size:20px; line-height:1.3; font-weight:700;'>
                    {Texto(titulo)}
                </h2>
                {paragrafo}";
        }

        private static string Paragrafo(string texto)
        {
            return $@"<p style='margin:0 0 16px; color:{CorTexto}; font-size:15px; line-height:1.6;'>{Texto(texto)}</p>";
        }

        private static string Aviso(string texto, TipoEmail tipo = TipoEmail.Informativo)
        {
            return $@"
                <div style='background-color:{CorClara(tipo)}; border:1px solid {CorBordaSuave(tipo)}; border-radius:12px; padding:16px; margin:22px 0;'>
                    <p style='margin:0; color:{CorEscura(tipo)}; font-size:14px; line-height:1.5;'>
                        {Texto(texto)}
                    </p>
                </div>";
        }

        private static string Botao(string texto, string url, TipoEmail tipo = TipoEmail.Informativo)
        {
            return $@"
                <div style='text-align:center; margin:26px 0;'>
                    <a href='{Texto(url)}' style='background-color:{CorPrincipal(tipo)}; color:#ffffff; text-decoration:none; padding:13px 28px; border-radius:10px; font-weight:700; display:inline-block; font-size:14px;'>
                        {Texto(texto)}
                    </a>
                </div>";
        }

        private static string CodigoDestaque(string codigo)
        {
            return $@"
                <div style='text-align:center; margin:26px 0;'>
                    <div style='display:inline-block; padding:16px 28px; background-color:#f8fafc; border:1px solid {CorBorda}; border-radius:12px; color:{CorTitulo}; font-size:26px; line-height:1; font-weight:700; letter-spacing:5px;'>
                        {Texto(codigo)}
                    </div>
                </div>";
        }

        private static string LinhaTabela(params string?[] colunas)
        {
            StringBuilder sb = new();
            sb.Append("<tr>");

            foreach (string? coluna in colunas)
            {
                sb.Append($@"
                    <td style='padding:12px; border-bottom:1px solid {CorBorda}; font-size:14px; color:{CorTexto}; vertical-align:top;'>
                        {Texto(coluna)}
                    </td>"
                );
            }

            sb.Append("</tr>");
            return sb.ToString();
        }

        private static string Tabela(string[] cabecalhos, string linhas, TipoEmail tipo = TipoEmail.Informativo)
        {
            StringBuilder th = new();

            foreach (string cabecalho in cabecalhos)
            {
                th.Append($@"
                    <th align='left' style='padding:12px; font-size:13px; color:#ffffff; border-bottom:1px solid {CorPrincipal(tipo)};'>
                        {Texto(cabecalho)}
                    </th>"
                );
            }

            return $@"
            <table width='100%' cellpadding='0' cellspacing='0' border='0' style='width:100%; border-collapse:collapse; border:1px solid {CorBorda}; border-radius:12px; overflow:hidden; margin-top:16px;'>
                <thead>
                    <tr style='background-color:{CorPrincipal(tipo)};'>
                        {th}
                    </tr>
                </thead>
                <tbody>
                    {linhas}
                </tbody>
            </table>";
        }

        private static string CardAgrupado(string titulo, string tabela, TipoEmail tipo = TipoEmail.Informativo)
        {
            return $@"
            <div style='margin:0 0 24px; border:1px solid {CorBorda}; border-radius:12px; overflow:hidden;'>
                <div style='background-color:{CorClara(tipo)}; border-bottom:1px solid {CorBordaSuave(tipo)}; padding:14px 18px; color:{CorEscura(tipo)}; font-size:15px; font-weight:700;'>
                    {Texto(titulo)}
                </div>
                <div style='padding:0;'>
                    {tabela}
                </div>
            </div>";
        }

        public static string GerarCorpoVerificacaoEmail(string email, string token, string apiPublicUrl)
        {
            string urlVerificacao = $"{apiPublicUrl.TrimEnd('/')}/api/Funcionario/verificar/email/{Uri.EscapeDataString(email)}/{Uri.EscapeDataString(token)}";

            string conteudo =
                TituloConteudo("Verifique seu e-mail", "Para ativar sua conta e começar a utilizar o sistema, confirme seu endereço de e-mail.") +
                Paragrafo("Clique no botão abaixo para concluir a verificação da sua conta.") +
                Botao("Confirmar e-mail", urlVerificacao) +
                Aviso("Se você não realizou este cadastro, pode ignorar este e-mail com segurança.");

            return CriarLayout("Confirmação de cadastro", "Confirmação de cadastro", conteudo);
        }

        public static string GerarCorpoRedefinirSenha(string email, string token, string apiPublicUrl)
        {
            string urlRedefinirSenha = $"{apiPublicUrl.TrimEnd('/')}/api/Funcionario/verificar/{Uri.EscapeDataString(email)}/{Uri.EscapeDataString(token)}";

            string conteudo =
                TituloConteudo("Redefinição de senha", "Recebemos uma solicitação para redefinir a senha da sua conta no sistema de agendamentos.") +
                Paragrafo("Clique no botão abaixo para criar uma nova senha.") +
                Botao("Redefinir senha", urlRedefinirSenha) +
                Aviso("Se você não solicitou esta redefinição, ignore este e-mail. Nenhuma alteração será feita na sua conta.") +
                Paragrafo("Por segurança, não compartilhe este link com ninguém.");

            return CriarLayout("Redefinição de senha", "Redefinição de senha", conteudo);
        }

        public static string GerarCorpoRelatorioAgendamentosDia(List<IGrouping<string, AgendamentosNotebooksModel>> agendamentosPorFuncionario)
        {
            StringBuilder grupos = new();

            foreach (IGrouping<string, AgendamentosNotebooksModel> funcionario in agendamentosPorFuncionario)
            {
                StringBuilder linhas = new();

                foreach (AgendamentosNotebooksModel agendamento in funcionario)
                {
                    string inicio = agendamento.HorarioInicio.HasValue ? FormatarHora(agendamento.HorarioInicio) : FormatarData(agendamento.Data);
                    string termino = agendamento.HorarioTermino.HasValue ? FormatarHora(agendamento.HorarioTermino) : FormatarData(agendamento.DataEntrega);

                    linhas.Append(
                        LinhaTabela(
                            agendamento.NotebookPatrimonio,
                            inicio, termino,
                            agendamento.Descricao
                        )
                    );
                }

                string tabela = Tabela(["Notebook", "Início / Retirada", "Término / Entrega", "Descrição"], linhas.ToString());
                grupos.Append(CardAgrupado(funcionario.Key, tabela));
            }

            string conteudo =
                TituloConteudo("Relatório de agendamentos de notebooks", "Confira abaixo os agendamentos de notebooks organizados por responsável.") +
                grupos +
                Aviso("Este relatório é gerado automaticamente pelo sistema.");

            return CriarLayout("Relatório de agendamentos de notebooks", "Relatório diário de notebooks", conteudo, TipoEmail.Informativo, 820);
        }

        public static string GerarCorpoRelatorioAgendamentoSuporteAudiovisual(List<IGrouping<string, AgendamentosModel>> agendamentosPorFuncionario)
        {
            DateOnly hoje = DateOnly.FromDateTime(DateTime.Now);
            StringBuilder grupos = new();

            foreach (IGrouping<string, AgendamentosModel> funcionario in agendamentosPorFuncionario)
            {
                StringBuilder linhas = new();

                foreach (AgendamentosModel agendamento in funcionario)
                {
                    linhas.Append(LinhaTabela(
                        agendamento.SalaName,
                        agendamento.Descricao,
                        FormatarHora(agendamento.HorarioInicio),
                        FormatarHora(agendamento.HorarioTermino)

                    ));
                }

                string tabela = Tabela(["Sala", "Motivo", "Início", "Término"], linhas.ToString());
                grupos.Append(CardAgrupado(funcionario.Key, tabela));
            }

            string conteudo =
                TituloConteudo("Relatório diário de suporte audiovisual", $"Data do relatório: {FormatarData(hoje)}") +
                grupos +
                Aviso("Este relatório apresenta os agendamentos com suporte de som organizados por responsável.");

            return CriarLayout("Relatório diário de suporte audiovisual", "Relatório diário de suporte audiovisual", conteudo, TipoEmail.Informativo, 820);
        }

        public static string GerarCorpoRelatorioAgendamentoRecursoMonitorado(
            List<IGrouping<string, AgendamentosModel>> agendamentosPorFuncionario,
            string resourceName)
        {
            DateOnly hoje = DateOnly.FromDateTime(DateTime.Now);
            StringBuilder grupos = new();

            foreach (IGrouping<string, AgendamentosModel> funcionario in agendamentosPorFuncionario)
            {
                StringBuilder linhas = new();

                foreach (AgendamentosModel agendamento in funcionario)
                {
                    linhas.Append(LinhaTabela(
                        agendamento.Descricao,
                        FormatarHora(agendamento.HorarioInicio),
                        FormatarHora(agendamento.HorarioTermino)
                    ));
                }

                string tabela = Tabela(["Descrição", "Início", "Término"], linhas.ToString());
                grupos.Append(CardAgrupado(funcionario.Key, tabela));
            }

            string conteudo =
                TituloConteudo($"Relatório diário - {resourceName}", $"Data do relatório: {FormatarData(hoje)}") +
                grupos +
                Aviso($"Este relatório apresenta os agendamentos de {resourceName} organizados por responsável.");

            return CriarLayout($"Relatório diário - {resourceName}", $"Relatório diário - {resourceName}", conteudo, TipoEmail.Informativo, 820);
        }

        public static string GerarCorpoConfirmacaoAgendamento(List<AgendamentosModel> agendamentos)
        {
            StringBuilder linhas = new();
            string dataAgendamento = agendamentos.Count > 0 ? FormatarData(agendamentos[0].Data) : "-";

            foreach (AgendamentosModel agendamento in agendamentos)
            {
                linhas.Append(LinhaTabela(
                    agendamento.SalaName,
                    FormatarData(agendamento.Data),
                    FormatarHora(agendamento.HorarioInicio),
                    FormatarHora(agendamento.HorarioTermino),
                    agendamento.Descricao
                ));
            }

            string conteudo =
                TituloConteudo("Agendamento confirmado", $"Seu agendamento para a data {dataAgendamento} foi confirmado com sucesso.") +
                Paragrafo("Confira abaixo os detalhes dos seus agendamentos.") +
                Tabela(["Sala", "Data", "Início", "Término", "Descrição"], linhas.ToString()) +
                Aviso("Caso precise realizar alterações, acesse o sistema de agendamentos.");

            return CriarLayout("Confirmação de agendamento", "Confirmação de agendamento", conteudo, TipoEmail.Informativo, 820);
        }

        public static string GerarCorpoLoginVerificacaoAutenticacao(string token)
        {
            string conteudo =
                TituloConteudo("Novo login detectado", "Identificamos uma nova tentativa de acesso à sua conta.") +
                Paragrafo("Para confirmar este login, utilize o código abaixo.") +
                CodigoDestaque(token) +
                Aviso("Este código é pessoal e não deve ser compartilhado.") +
                Paragrafo("Se você não reconhece esta atividade, recomendamos alterar sua senha imediatamente.");

            return CriarLayout("Verificação de segurança", "Verificação de segurança", conteudo);
        }

        public static string GerarCorpoConfirmacaoDeAgendamentoNotebooksDia(List<AgendamentosNotebooksModel> agendamentos, DateOnly data)
        {
            StringBuilder linhas = new();

            foreach (AgendamentosNotebooksModel notebook in agendamentos)
            {
                linhas.Append(LinhaTabela(
                    notebook.NotebookPatrimonio,
                    FormatarHora(notebook.HorarioInicio),
                    FormatarHora(notebook.HorarioTermino),
                    notebook.Descricao
                ));
            }

            string conteudo =
                TituloConteudo("Agendamento de notebook confirmado", $"Seu agendamento de notebook(s) para a data {FormatarData(data)} foi realizado com sucesso.") +
                Paragrafo("Confira os detalhes abaixo.") +
                Tabela(["Notebook", "Início", "Término", "Descrição"], linhas.ToString()) +
                Aviso("Caso precise alterar ou cancelar o agendamento, acesse o sistema.");

            return CriarLayout("Confirmação de agendamento", "Confirmação de agendamento de notebooks", conteudo, TipoEmail.Informativo, 820);
        }

        public static string GerarCorpoConfirmacaoDeAgendamentoNotebooksData(List<AgendamentosNotebooksModel> agendamentos, DateOnly data)
        {
            StringBuilder linhas = new();

            foreach (AgendamentosNotebooksModel notebook in agendamentos)
            {
                linhas.Append(LinhaTabela(
                    notebook.NotebookPatrimonio,
                    FormatarData(notebook.Data),
                    FormatarData(notebook.DataEntrega),
                    notebook.Descricao
                ));
            }

            string conteudo =
                TituloConteudo("Agendamento de notebook confirmado", $"O agendamento de notebook(s) para a data {FormatarData(data)} foi realizado com sucesso.") +
                Paragrafo("Confira abaixo a data de retirada e entrega dos equipamentos.") +
                Tabela(["Notebook", "Data retirada", "Data entrega", "Descrição"], linhas.ToString()) +
                Aviso("Certifique-se de devolver os equipamentos dentro do prazo informado.");

            return CriarLayout("Confirmação de agendamento", "Confirmação de agendamento de notebooks", conteudo, TipoEmail.Informativo, 820);
        }

        public static string GerarCorpoConfirmacaoAgendamentoDispositivosDiversos(List<AgendamentosDispositivosDiversosModel> agendamentos)
        {
            StringBuilder linhas = new();
            string dataAgendamento = agendamentos.Count > 0 ? FormatarData(agendamentos[0].Data) : "-";

            foreach (AgendamentosDispositivosDiversosModel agendamento in agendamentos)
            {
                linhas.Append(LinhaTabela(
                    agendamento.Nome,
                    agendamento.Patrimonio,
                    FormatarData(agendamento.Data),
                    FormatarHora(agendamento.HorarioInicio),
                    FormatarHora(agendamento.HorarioFim),
                    agendamento.Descricao
                ));
            }

            string conteudo =
                TituloConteudo("Agendamento de dispositivo confirmado", $"Seu agendamento para a data {dataAgendamento} foi confirmado com sucesso.") +
                Paragrafo("Confira abaixo os detalhes do agendamento.") +
                Tabela(["Dispositivo", "Patrimônio", "Data", "Início", "Término", "Descrição"], linhas.ToString()) +
                Aviso("Caso precise alterar ou cancelar o agendamento, acesse o sistema.");

            return CriarLayout("Confirmação de agendamento", "Confirmação de agendamento de dispositivos diversos", conteudo, TipoEmail.Informativo, 860);
        }

        public static string GerarCorpoCancelamentoPorDesativacaoAgendamentoDispositivosDiversos(List<AgendamentosDispositivosDiversosModel> agendamentos)
        {
            StringBuilder linhas = new();

            foreach (AgendamentosDispositivosDiversosModel agendamento in agendamentos)
            {
                linhas.Append(LinhaTabela(
                    agendamento.Nome,
                    agendamento.Patrimonio,
                    FormatarData(agendamento.Data),
                    FormatarHora(agendamento.HorarioInicio),
                    FormatarHora(agendamento.HorarioFim),
                    agendamento.Descricao
                ));
            }

            string conteudo =
                TituloConteudo("Agendamentos de dispositivos cancelados", "Os agendamentos abaixo foram cancelados devido à desativação do dispositivo no sistema.") +
                Aviso("Caso ainda seja necessário utilizar algum dispositivo, realize um novo agendamento em uma data disponível.", TipoEmail.Cancelamento) +
                Tabela(["Dispositivo", "Patrimônio", "Data", "Início", "Término", "Descrição"], linhas.ToString(), TipoEmail.Cancelamento) +
                Paragrafo("Estes cancelamentos foram realizados automaticamente pelo sistema.");

            return CriarLayout("Cancelamento de agendamento", "Cancelamento de agendamento de dispositivos diversos", conteudo, TipoEmail.Cancelamento, 860);
        }

        public static string GerarCorpoCancelamentoPorDesativacaoAgendamentoNotebooks(List<AgendamentosNotebooksModel> agendamentos)
        {
            StringBuilder linhas = new();

            foreach (AgendamentosNotebooksModel agendamento in agendamentos)
            {
                linhas.Append(LinhaTabela(
                    agendamento.NotebookPatrimonio,
                    FormatarData(agendamento.Data),
                    FormatarData(agendamento.DataEntrega),
                    FormatarHora(agendamento.HorarioInicio),
                    FormatarHora(agendamento.HorarioTermino),
                    agendamento.Descricao
                ));
            }

            string conteudo =
                TituloConteudo("Agendamentos de notebooks cancelados", "Os agendamentos abaixo foram cancelados devido à desativação do agendamento no sistema.") +
                Aviso("Caso ainda seja necessário utilizar algum notebook, realize um novo agendamento em uma data disponível.", TipoEmail.Cancelamento) +
                Tabela(["Patrimônio", "Data", "Data entrega", "Início", "Término", "Descrição"], linhas.ToString(), TipoEmail.Cancelamento) +
                Paragrafo("Estes cancelamentos foram realizados automaticamente pelo sistema.");

            return CriarLayout("Cancelamento de agendamento", "Cancelamento de agendamento de notebooks", conteudo, TipoEmail.Cancelamento, 860);
        }

        public static string GerarCorpoCancelamentoPorDesativacaoAgendamentoSala(List<AgendamentosModel> agendamentos)
        {
            StringBuilder linhas = new();

            foreach (AgendamentosModel agendamento in agendamentos)
            {
                linhas.Append(LinhaTabela(
                    agendamento.SalaName,
                    FormatarData(agendamento.Data),
                    FormatarHora(agendamento.HorarioInicio),
                    FormatarHora(agendamento.HorarioTermino),
                    agendamento.Descricao
                ));
            }

            string conteudo =
                TituloConteudo("Agendamentos de salas cancelados", "Os agendamentos das salas abaixo foram cancelados devido à desativação do agendamento no sistema.") +
                Aviso("Caso ainda seja necessário utilizar alguma sala, realize um novo agendamento em uma data disponível.", TipoEmail.Cancelamento) +
                Tabela(["Sala", "Data", "Início", "Término", "Descrição"], linhas.ToString(), TipoEmail.Cancelamento) +
                Paragrafo("Estes cancelamentos foram realizados automaticamente pelo sistema.");

            return CriarLayout("Cancelamento de agendamento", "Cancelamento de agendamento de salas", conteudo, TipoEmail.Cancelamento, 820);
        }

        public static string GerarCorpoCancelamentoPorDataBloqueioSala(List<AgendamentosModel> agendamentos)
        {
            StringBuilder linhas = new();

            foreach (AgendamentosModel agendamento in agendamentos)
            {
                linhas.Append(LinhaTabela(
                    agendamento.SalaName,
                    FormatarData(agendamento.Data),
                    FormatarHora(agendamento.HorarioInicio),
                    FormatarHora(agendamento.HorarioTermino),
                    agendamento.Descricao
                ));
            }

            string conteudo =
                TituloConteudo("Agendamentos de salas cancelados", "Informamos que os agendamentos abaixo foram cancelados automaticamente devido ao bloqueio da data no sistema.") +
                Aviso("Caso ainda seja necessário utilizar alguma sala, realize um novo agendamento em uma data disponível.", TipoEmail.Cancelamento) +
                Tabela(["Sala", "Data", "Início", "Término", "Descrição"], linhas.ToString(), TipoEmail.Cancelamento) +
                Paragrafo("O cancelamento foi aplicado automaticamente para evitar conflitos com a data bloqueada.");

            return CriarLayout("Cancelamento por bloqueio de data", "Cancelamento por bloqueio de data", conteudo, TipoEmail.Cancelamento, 820);
        }

        public static string GerarCorpoCancelamentoPorDataBloqueioNotebook(List<AgendamentosNotebooksModel> agendamentos)
        {
            StringBuilder linhas = new();

            foreach (AgendamentosNotebooksModel agendamento in agendamentos)
            {
                linhas.Append(LinhaTabela(
                    agendamento.NotebookPatrimonio,
                    FormatarData(agendamento.Data),
                    FormatarData(agendamento.DataEntrega),
                    FormatarHora(agendamento.HorarioInicio),
                    FormatarHora(agendamento.HorarioTermino),
                    agendamento.Descricao
                ));
            }

            string conteudo =
                TituloConteudo("Agendamentos de notebooks cancelados", "Informamos que os agendamentos abaixo foram cancelados automaticamente devido ao bloqueio da data no sistema.") +
                Aviso("Caso ainda seja necessário utilizar algum notebook, realize um novo agendamento em uma data disponível.", TipoEmail.Cancelamento) +
                Tabela(["Patrimônio", "Data retirada", "Data entrega", "Início", "Término", "Descrição"], linhas.ToString(), TipoEmail.Cancelamento) +
                Paragrafo("O cancelamento foi aplicado automaticamente para evitar conflitos com a data bloqueada.");

            return CriarLayout("Cancelamento por bloqueio de data", "Cancelamento por bloqueio de data", conteudo, TipoEmail.Cancelamento, 860);
        }

        public static string GerarCorpoCancelamentoPorDataBloqueioDispositivosDiversos(List<AgendamentosDispositivosDiversosModel> agendamentos)
        {
            StringBuilder linhas = new();

            foreach (AgendamentosDispositivosDiversosModel agendamento in agendamentos)
            {
                linhas.Append(LinhaTabela(
                    agendamento.Nome,
                    agendamento.Patrimonio,
                    FormatarData(agendamento.Data),
                    FormatarHora(agendamento.HorarioInicio),
                    FormatarHora(agendamento.HorarioFim),
                    agendamento.Descricao
                ));
            }

            string conteudo =
                TituloConteudo("Agendamentos de dispositivos cancelados", "Informamos que os agendamentos abaixo foram cancelados automaticamente devido ao bloqueio da data no sistema.") +
                Aviso("Caso ainda seja necessário utilizar algum dispositivo, realize um novo agendamento em uma data disponível.", TipoEmail.Cancelamento) +
                Tabela(["Dispositivo", "Patrimônio", "Data", "Início", "Término", "Descrição"], linhas.ToString(), TipoEmail.Cancelamento) +
                Paragrafo("O cancelamento foi aplicado automaticamente para evitar conflitos com a data bloqueada.");

            return CriarLayout("Cancelamento por bloqueio de data", "Cancelamento por bloqueio de data", conteudo, TipoEmail.Cancelamento, 860);
        }

        public static string GerarCorpoCancelamentoAgendamento(string nomeFuncionario, string nomeSala, DateOnly dataHora, TimeSpan inicio, TimeSpan fim)
        {
            string data = dataHora.ToString("dd/MM/yyyy");
            string inicioHora = inicio.ToString(@"hh\:mm");
            string fimHora = fim.ToString(@"hh\:mm");


            string linhas = LinhaTabela(
                nomeFuncionario,
                nomeSala,
                data,
                inicioHora,
                fimHora
            );

            string conteudo =
                TituloConteudo(
                    "Agendamento cancelado",
                    "Um agendamento vinculado a você foi cancelado no sistema."
                ) +
                Paragrafo(
                    $"O funcionário {nomeFuncionario} desfez o agendamento da sala {nomeSala} marcado para o dia {data} das {inicioHora} às {fimHora}."
                ) +
                Tabela(
                    ["Cancelado por", "Sala", "Data", "Início", "Término"],
                    linhas,
                    TipoEmail.Cancelamento
                ) +
                Paragrafo(
                    "Este aviso foi enviado automaticamente para informar os funcionários envolvidos no agendamento."
                );

            return CriarLayout(
                "Cancelamento de agendamento",
                "Cancelamento de agendamento",
                conteudo,
                TipoEmail.Cancelamento,
                760
            );
        }

        public static string GerarCorpoCancelamentoAgendamentoSalaFuncionario(
            AgendamentosModel agendamento,
            string emailPessoaCancelou,
            string emailFuncionario
        )
        {
            string linhas = LinhaTabela(
                emailPessoaCancelou,
                emailFuncionario,
                agendamento.SalaName,
                FormatarData(agendamento.Data),
                FormatarHora(agendamento.HorarioInicio),
                FormatarHora(agendamento.HorarioTermino),
                agendamento.Descricao
            );

            string conteudo =
                TituloConteudo(
                    "Agendamento de sala cancelado",
                    "Informamos que um agendamento de sala vinculado ao seu usuário foi cancelado."
                ) +
                Paragrafo(
                    "O agendamento abaixo precisou ser cancelado no sistema. Confira as informações do cancelamento e, caso ainda seja necessário utilizar a sala, realize um novo agendamento em uma data disponível."
                ) +
                Aviso(
                    $"Cancelamento realizado por: {emailPessoaCancelou}",
                    TipoEmail.Cancelamento
                ) +
                Tabela(
                    [
                        "Cancelado por",
                "Funcionário",
                "Sala",
                "Data",
                "Início",
                "Término",
                "Motivo / Descrição"
                    ],
                    linhas,
                    TipoEmail.Cancelamento
                ) +
                Paragrafo(
                    "Este aviso foi enviado automaticamente para informar sobre o cancelamento do agendamento de sala."
                );

            return CriarLayout(
                "Cancelamento de agendamento de sala",
                "Cancelamento de agendamento de sala",
                conteudo,
                TipoEmail.Cancelamento,
                860
            );
        }
    }
}
