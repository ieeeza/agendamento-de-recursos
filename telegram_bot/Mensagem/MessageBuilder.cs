using System.Text;
using telegram_bot.DTOs.response;
using telegram_bot.Helpers;

namespace telegram_bot.Mensagem
{
    public static class MessageBuilder
    {
        public static string BuildAgendamentosMessage(List<AgendamentosSalaResponseDto>? agendamentosSalas, List<AgendamentosNotebooksResponseDto>? agendamentosNotebooks)
        {
            StringBuilder sb = new();

            if (agendamentosSalas != null && agendamentosSalas.Count > 0)
            {
                foreach (AgendamentosSalaResponseDto agendamento in agendamentosSalas)
                {
                    string inicio = FormatTime.FormatarDataHora(agendamento.HorarioInicio);
                    string fim = FormatTime.FormatarDataHora(agendamento.HorarioTermino);

                    sb.AppendLine($"Sala: {agendamento.SalaName}");
                    sb.AppendLine($"Data: {agendamento.Data}");
                    sb.AppendLine($"Horário: {inicio} - {fim}");
                    sb.AppendLine($"Suporte de som: {agendamento.Som}");
                    sb.AppendLine($"Descrição: {agendamento.Descricao}");
                    sb.AppendLine();
                }
            }
            else
            {
                sb.AppendLine("Nenhum agendamento de sala encontrado.");
            }

            sb.AppendLine("----------------------------------------------------");
            sb.AppendLine();

            if (agendamentosNotebooks != null && agendamentosNotebooks.Count > 0)
            {
                foreach (AgendamentosNotebooksResponseDto agendamento in agendamentosNotebooks)
                {
                    sb.AppendLine($"Notebook: {agendamento.NotebookPatrimonio}");
                    sb.AppendLine($"Data: {agendamento.Data}");

                    if (agendamento.DataEntrega is not null)
                    {
                        sb.AppendLine($"Data de Entrega: {agendamento.DataEntrega}");
                    }
                    else
                    {
                        sb.AppendLine($"Inicio: {FormatTime.FormatarDataHora(agendamento.HorarioInicio)}");
                        sb.AppendLine($"Fim: {FormatTime.FormatarDataHora(agendamento.HorarioTermino)}");
                    }

                    sb.AppendLine();
                }
            }
            else
            {
                sb.AppendLine("Nenhum agendamento de notebook encontrado.");
            }

            return sb.ToString();
        }
    }
}

