using authAPI.Funcionario;

namespace authAPI.RefreshToken
{
    public class RefreshTokenModel
    {
        public int Id { get; set; }
        public int FuncionarioId { get; set; }
        public FuncionarioModel? Funcionario { get; set; }
        public string TokenHash { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime ExpiresAt { get; set; }
        public bool Revoked { get; set; }
        public DateTime? RevokedAt { get; set; }
        public bool Used { get; set; }
        public DateTime? UsedAt { get; set; }
        public int? ReplacedByTokenId { get; set; }
        public RefreshTokenModel? ReplacedByToken { get; set; }
        public string? ReasonRevoked { get; set; }
    }
}
