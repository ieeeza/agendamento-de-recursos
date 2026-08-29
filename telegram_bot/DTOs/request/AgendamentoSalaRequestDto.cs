namespace telegram_bot.DTOs.request
{
    public class AgendamentoSalaRequestDto
    {
        public required string SalaName { get; set; }
        public required string FuncionarioName { get; set; }
        public required DateOnly Data { get; set; }
        public required string Descricao { get; set; }
        public required TimeSpan HorarioInicio { get; set; }
        public required TimeSpan HorarioTermino { get; set; }
        public required bool Som { get; set; } = false;
        public bool Ativo { get; set; } = true;
    }
}
