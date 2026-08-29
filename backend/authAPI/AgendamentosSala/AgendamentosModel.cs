using System.ComponentModel.DataAnnotations;

namespace authAPI.AgendamentosSala
{
    public class AgendamentosModel
    {
        [Key] public int Id { get; set; }
        [Required] public required string SalaName { get; set; }
        [Required] public required string FuncionarioName { get; set; }
        [Required] public required DateOnly Data { get; set; }
        [Required] public required string Descricao { get; set; }
        [Required] public required TimeSpan HorarioInicio { get; set; }
        [Required] public required TimeSpan HorarioTermino { get; set; }
        [Required] public required bool Som { get; set; } = false;
        public bool Ativo { get; set; } = true;
    }
}
