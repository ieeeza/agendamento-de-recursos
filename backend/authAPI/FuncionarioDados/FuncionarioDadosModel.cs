using System.ComponentModel.DataAnnotations;

namespace authAPI.FuncionarioDados
{
    public class FuncionarioDadosModel
    {
        [Key]
        public int Id { get; set; }
        public required int FuncionarioId { get; set; }
        [DataType(DataType.PhoneNumber)]
        public string? PhoneNumber { get; set; }
    }
}
