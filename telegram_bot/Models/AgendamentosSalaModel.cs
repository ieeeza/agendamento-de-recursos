namespace telegram_bot.Models
{
    public class AgendamentosSalaModel
    {
        public int Id { get; set; }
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
