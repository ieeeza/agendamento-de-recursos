using System.ComponentModel.DataAnnotations;

namespace authAPI.Sala
{
    public class SalaModel
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public required string SalaName { get; set; }
        [Required]
        public required string SalaDescription { get; set; }
        public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
        public DateTime DataAlteracao { get; set; } = DateTime.UtcNow;
    }
}
