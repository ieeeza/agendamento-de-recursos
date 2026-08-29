namespace telegram_bot.DTOs.request
{
    public class AgendamentosNotebooksRequestDto
    {
        public required string NotebookPatrimonio { get; set; }
        public required string FuncionarioName { get; set; }
        public required DateOnly Data { get; set; }
        public required string Descricao { get; set; }
        public required TimeSpan HorarioInicio { get; set; }
        public required TimeSpan HorarioTermino { get; set; }
        public bool Ativo { get; set; } = true;
        public bool DiaTodo { get; set; } = false;
    }
}
