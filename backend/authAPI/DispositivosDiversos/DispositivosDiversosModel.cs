using System.ComponentModel.DataAnnotations;

namespace authAPI.DispositivosDiversos
{
    public class DispositivosDiversosModel
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public required string Patrimonio { get; set; }
        [Required]
        public required string Nome { get; set; }
        [Required]
        public required string Tipo { get; set; }
        [Required]
        public required string Descricao { get; set; }
        public bool Ativo { get; set; } = true;
        public DateTime DataAlteracao { get; set; } = DateTime.UtcNow;
        public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
    }
}
