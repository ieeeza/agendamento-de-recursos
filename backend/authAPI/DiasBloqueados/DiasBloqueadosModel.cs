using System.ComponentModel.DataAnnotations;

namespace authAPI.DiasBloqueados
{
    public class DiasBloqueadosModel
    {
        [Key]
        public int Id { get; set; }
        public string NomeSala { get; set; } = string.Empty;
        public required DateOnly Data { get; set; }
        public required DateOnly DataFim { get; set; }
        public required string Motivo { get; set; } = string.Empty;
        public bool Ativo { get; set; } = true;
        public required string CriadoPor { get; set; }
        public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
    }
}
