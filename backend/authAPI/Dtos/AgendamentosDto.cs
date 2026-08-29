namespace authAPI.Dtos
{
    public class AgendamentosDados
    {
        public required DateOnly Data { get; set; }
        public required TimeSpan Inicio { get; set; }
        public required TimeSpan Fim { get; set; }
    }
}
