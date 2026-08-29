using authAPI.Tokens.Enums;
using System.ComponentModel.DataAnnotations;

namespace authAPI.Tokens
{
    public class TokensModel
    {
        [Key]
        public int Id { get; set; }
        public required int UserId { get; set; }
        public string Token { get; set; } = string.Empty;
        public TokenPurposeEnum Purpose { get; set; }
        public DateOnly CreatedAt { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow);
        public DateTime TokenExpiration { get; set; }
        public bool IsExpired { get; set; }
    }
}
