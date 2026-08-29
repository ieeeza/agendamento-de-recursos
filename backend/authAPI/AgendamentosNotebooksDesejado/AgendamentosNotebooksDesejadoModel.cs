using System.ComponentModel.DataAnnotations;
using static authAPI.AgendamentosNotebooksDesejado.EnumsNotebooks;

namespace authAPI.AgendamentosNotebooksDesejado
{
    public class AgendamentosNotebooksDesejadoModel
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public required string FuncionarioName { get; set; }
        [Required]
        public required string NotebookPatrimonio { get; set; }
        [Required]
        public required DateOnly Data { get; set; }
        [Required]
        public required string Descricao { get; set; }
        public TimeSpan HorarioInicio { get; set; }
        public TimeSpan HorarioTermino { get; set; }
        public bool Ativo { get; set; }
        [Required]
        public required bool DiaTodo { get; set; } = false;

        public DateTime CriadoEm { get; set; } = DateTime.UtcNow;

        public StatusDesseAgendamentoNotebook Status { get; set; } = StatusDesseAgendamentoNotebook.Aguardando;
    }
}
