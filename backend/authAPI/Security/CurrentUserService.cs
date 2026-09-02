using authAPI.Exceptions;
using authAPI.Funcionario;
using authAPI.Funcionario.Interface;
using System.Security.Claims;

namespace authAPI.Security
{
    public class CurrentUserService(
        IHttpContextAccessor httpContextAccessor,
        IFuncionarioRepositoryInterface funcionarioRepository
    )
    {
        private FuncionarioModel? currentUser;

        public async Task<FuncionarioModel> GetRequiredUser()
        {
            if (currentUser is not null)
                return currentUser;

            ClaimsPrincipal? principal = httpContextAccessor.HttpContext?.User;
            string? idClaim = principal?.FindFirstValue(ClaimTypes.NameIdentifier);

            if (principal?.Identity?.IsAuthenticated != true || !int.TryParse(idClaim, out int userId))
                throw new UnauthorizedException("Sessão inválida ou expirada.");

            FuncionarioModel funcionario = await funcionarioRepository.BuscarUsuarioPorID(userId)
                ?? throw new UnauthorizedException("Usuário da sessão não foi encontrado.");

            if (!funcionario.Ativo)
                throw new UnauthorizedException("Acesso negado. Funcionário inativo.");

            currentUser = funcionario;
            return funcionario;
        }

        public async Task EnsureAdmin()
        {
            FuncionarioModel funcionario = await GetRequiredUser();

            if (!funcionario.IsAdmin)
                throw new ForbiddenException("Acesso negado. Usuário não é administrador.");
        }

        public async Task EnsureSelfOrAdmin(string email)
        {
            FuncionarioModel funcionario = await GetRequiredUser();

            if (!funcionario.IsAdmin && !string.Equals(funcionario.Name, email, StringComparison.OrdinalIgnoreCase))
                throw new ForbiddenException("Acesso negado a dados de outro funcionário.");
        }
    }
}
