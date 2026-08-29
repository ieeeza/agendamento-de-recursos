using System.ComponentModel.DataAnnotations;

namespace authAPI.Funcionario
{
    public class FuncionarioModel
    {
        [Key]
        public int Id { get; set; }
        public required string Name { get; set; }
        public required string PasswordHash { get; set; }
        public required bool IsAdmin { get; set; } = false;
        public DateTime? LastVerify { get; set; }
        public bool EmailVerified { get; set; } = false;
        public bool Ativo { get; set; } = true;
        public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
        public DateTime DataAlteracao { get; set; } = DateTime.UtcNow;
    }
}
