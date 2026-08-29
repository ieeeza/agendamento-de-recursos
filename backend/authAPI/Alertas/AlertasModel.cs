using System.ComponentModel.DataAnnotations;

namespace authAPI.Alertas
{
    public class AlertasModel
    {
        [Key]
        public int Id { get; set; }
        public required string Titulo { get; set; }
        public required string Mensagem { get; set; }
        public required string CriadoPor { get; set; }
        public DateTime CriadoEm { get; set; } = DateTime.UtcNow;

    }
}
