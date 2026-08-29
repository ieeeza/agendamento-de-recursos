namespace telegram_bot.Models
{
    public class FuncionarioModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public bool ADM { get; set; } = false;
        public DateTime? LastVerify { get; set; }
        public string? Funcao { get; set; } = null;
        public bool EmailVerified { get; set; } = false;
        public string? Token { get; set; }
        public bool Ativo { get; set; } = true;
        public DateTime? TokenExpiration { get; set; }
        public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
        public DateTime DataAlteracao { get; set; } = DateTime.UtcNow;
    }
}
