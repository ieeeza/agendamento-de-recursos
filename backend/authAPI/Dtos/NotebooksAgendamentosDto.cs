namespace authAPI.Dtos
{
    public class NotebooksAgendamentosDados
    {
        public required DateOnly Data { get; set; }
        public DateOnly? DataEntrega { get; set; }
        public TimeSpan? Inicio { get; set; }
        public TimeSpan? Fim { get; set; }
    }
}
