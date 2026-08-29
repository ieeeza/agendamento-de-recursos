using System.ComponentModel.DataAnnotations;

namespace authAPI.Notebooks
{
    public class NotebooksModel
    {
        [Key]
        public int Id { get; set; }
        public string? Patrimonio { get; set; } = null;
        public string? Model { get; set; } = null;
        public bool Disponivel { get; set; } = true;
        public string? Observacao { get; set; } = null;
    }
}
