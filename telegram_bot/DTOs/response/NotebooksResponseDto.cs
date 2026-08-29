namespace telegram_bot.DTOs.response
{
    public class NotebooksResponseDto
    {
        public int Id { get; set; }
        public required string Patrimonio { get; set; }
        public required string Model { get; set; }
        public bool Disponivel { get; set; }
        public required string Observacao { get; set; }
    }
}
