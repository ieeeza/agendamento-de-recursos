using authAPI.Exceptions;
using authAPI.Funcionario;
using authAPI.Funcionario.Interface;
using authAPI.Security;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace authAPI.Tests.Security;

public class CurrentUserServiceTests
{
    [Fact]
    public async Task EnsureAdmin_RejectsAuthenticatedRegularUser()
    {
        FuncionarioModel user = CreateUser(isAdmin: false);
        CurrentUserService service = CreateService(user);

        await Assert.ThrowsAsync<ForbiddenException>(() => service.EnsureAdmin());
    }

    [Fact]
    public async Task GetRequiredUser_RejectsInactiveUser()
    {
        FuncionarioModel user = CreateUser(isAdmin: true, ativo: false);
        CurrentUserService service = CreateService(user);

        await Assert.ThrowsAsync<UnauthorizedException>(() => service.GetRequiredUser());
    }

    [Fact]
    public async Task EnsureSelfOrAdmin_DoesNotTrustAnotherEmail()
    {
        FuncionarioModel user = CreateUser(isAdmin: false);
        CurrentUserService service = CreateService(user);

        await service.EnsureSelfOrAdmin("USER@EXAMPLE.COM");
        await Assert.ThrowsAsync<ForbiddenException>(() => service.EnsureSelfOrAdmin("other@example.com"));
    }

    private static CurrentUserService CreateService(FuncionarioModel user)
    {
        ClaimsIdentity identity = new(
            [new Claim(ClaimTypes.NameIdentifier, user.Id.ToString())],
            "test");
        DefaultHttpContext context = new() { User = new ClaimsPrincipal(identity) };

        return new CurrentUserService(
            new HttpContextAccessor { HttpContext = context },
            new FakeFuncionarioRepository(user));
    }

    private static FuncionarioModel CreateUser(bool isAdmin, bool ativo = true) => new()
    {
        Id = 42,
        Name = "user@example.com",
        PasswordHash = "not-used",
        IsAdmin = isAdmin,
        Ativo = ativo,
        EmailVerified = true
    };

    private sealed class FakeFuncionarioRepository(FuncionarioModel user) : IFuncionarioRepositoryInterface
    {
        public Task<FuncionarioModel?> BuscarUsuarioPorID(int id) => Task.FromResult(id == user.Id ? user : null);
        public Task<FuncionarioModel?> BuscarUsuarioPorEmail(string email) => Task.FromResult<FuncionarioModel?>(null);
        public Task<List<string>> BuscarEmailFuncionariosPorIds(List<int> ids) => Task.FromResult<List<string>>([]);
        public Task<bool> ChecaSeFuncionarioExisteAtivo(string email) => Task.FromResult(false);
        public Task<bool> ChecaSeFuncionarioExisteInativo(string email) => Task.FromResult(false);
        public Task<List<string>> AdministradoresAtivos() => Task.FromResult<List<string>>([]);
        public Task CriarFuncionario(FuncionarioModel novoFuncionario) => Task.CompletedTask;
        public Task AtualizarUsuario(FuncionarioModel funcionario) => Task.CompletedTask;
        public Task ChecaSeUsuarioExistePorId(int id) => Task.CompletedTask;
        public Task ChecaSeUsuarioExistePorEmail(string email) => Task.CompletedTask;
    }
}
