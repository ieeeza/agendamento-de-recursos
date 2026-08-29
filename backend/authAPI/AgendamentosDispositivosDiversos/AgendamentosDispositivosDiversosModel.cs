using System.ComponentModel.DataAnnotations;

namespace authAPI.AgendamentosDispositivosDiversos
{
    public class AgendamentosDispositivosDiversosModel
    {
        [Key] public int Id { get; set; }
        [Required] public required string EmailFuncionario { get; set; }
        [Required] public required string Patrimonio { get; set; }
        [Required] public required string Nome { get; set; }
        [Required] public required DateOnly Data { get; set; }
        [Required] public required TimeOnly HorarioInicio { get; set; }
        [Required] public required TimeOnly HorarioFim { get; set; }
        [Required] public required string Descricao { get; set; }
        public bool Ativo { get; set; } = true;
    }
}
