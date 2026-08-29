namespace telegram_bot.Helpers
{
    public static class FormatTime
    {
        public static string FormatarDataHora(TimeSpan? dataHoraAtual)
        {
            return dataHoraAtual?.ToString(@"hh\:mm") ?? string.Empty;
        }
    }
}
