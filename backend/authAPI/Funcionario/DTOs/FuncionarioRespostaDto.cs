using authAPI.RefreshToken.DTOs.response;

namespace authAPI.Funcionario.DTOs
{
    public class FuncionarioRespostaDto
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public string? Funcao { get; set; }
        public required bool IsAdmin { get; set; }
        public TokenResponseDto? TokenResponse { get; set; }
        public string? LoginChallengeToken { get; set; }
    }
}
