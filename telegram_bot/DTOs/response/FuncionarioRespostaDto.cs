namespace telegram_bot.DTOs.response
{
    public class FuncionarioRespostaDto
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public string? Funcao { get; set; }
        public required bool ADM { get; set; }
    }
}
