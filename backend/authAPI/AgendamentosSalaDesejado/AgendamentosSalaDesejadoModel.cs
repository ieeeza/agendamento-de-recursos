using System.ComponentModel.DataAnnotations;
using static authAPI.AgendamentosSalaDesejado.EnumsSala;

namespace authAPI.AgendamentosSalaDesejado
{
    public class AgendamentosSalaDesejadoModel
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [DataType(DataType.EmailAddress)]
        public required string FuncionarioName { get; set; }
        [Required]
        public required string Sala { get; set; }
        [Required]
        public DateOnly Data { get; set; }
        [Required]
        public TimeSpan Inicio { get; set; }
        [Required]
        public TimeSpan Fim { get; set; }
        [Required]
        [StringLength(150, MinimumLength = 10)]
        public required string Descricao { get; set; }
        public bool Som { get; set; }
        public bool Ativo { get; set; } = true;

        public DateTime CriadoEm { get; set; } = DateTime.UtcNow;

        public StatusDesseAgendamentoSala Status { get; set; } = StatusDesseAgendamentoSala.Aguardando;
    }
}
