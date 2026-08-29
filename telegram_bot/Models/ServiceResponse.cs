namespace telegram_bot.Models
{
    public class ServiceResponse<T>
    {
        public T? Dados { get; set; }
        public string Mensagem { get; set; } = string.Empty;
        public bool Sucesso { get; set; } = true;
        public int StatusCode { get; set; }
        public string? AuthCookieHeader { get; set; }
    }
}
