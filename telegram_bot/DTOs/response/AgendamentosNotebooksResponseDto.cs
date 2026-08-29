namespace telegram_bot.DTOs.response
{
    public class AgendamentosNotebooksResponseDto
    {
        public required string NotebookPatrimonio { get; set; }
        public required string FuncionarioName { get; set; }
        public required DateOnly Data { get; set; }
        public DateOnly? DataEntrega { get; set; }
        public required string Descricao { get; set; }
        public TimeSpan? HorarioInicio { get; set; }
        public TimeSpan? HorarioTermino { get; set; }
        public required bool Ativo { get; set; }
        public required bool DiaTodo { get; set; } = false;
    }
}
