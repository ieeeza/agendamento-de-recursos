namespace authAPI.AgendamentosSala.CriarAgendamentosSala.DTOs
{
    public class AgendamentosSalaFuncao
    {
        public required string FuncionarioEmail { get; set; }
        public required string FuncaoNome { get; set; }
        public required string SalaNome { get; set; }
        public DateOnly DataInicio { get; set; }
        public DateOnly DataFim { get; set; }
        public required List<DateOnly> DatasAgendamento { get; set; }
        public required TimeOnly HorarioInicio { get; set; }
        public required TimeOnly HorarioFim { get; set; }
        public required string Descricao { get; set; }
    }
}
