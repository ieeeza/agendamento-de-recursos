using System.ComponentModel.DataAnnotations;

namespace authAPI.AgendamentosNotebooks
{
    public class AgendamentosNotebooksModel
    {
        [Key] public int Id { get; set; }
        [Required] public required string NotebookPatrimonio { get; set; }
        [Required] public required string FuncionarioName { get; set; }
        [Required] public required DateOnly Data { get; set; }
        public DateOnly? DataEntrega { get; set; }
        [Required] public required string Descricao { get; set; }
        public TimeSpan? HorarioInicio { get; set; }
        public TimeSpan? HorarioTermino { get; set; }
        public bool Ativo { get; set; }
        [Required] public required bool DiaTodo { get; set; } = false;
    }
}
