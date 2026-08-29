using authAPI.DataContext;
using authAPI.Exceptions;
using authAPI.Funcionario.Interface;
using Microsoft.EntityFrameworkCore;

namespace authAPI.Funcionario
{
    public class FuncionarioRepository(ApplicationDbContext context) : IFuncionarioRepositoryInterface
    {
        public async Task<FuncionarioModel?> BuscarUsuarioPorID(int id)
        {
            return await context.Funcionarios.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<FuncionarioModel?> BuscarUsuarioPorEmail(string email)
        {
            return await context.Funcionarios.FirstOrDefaultAsync(x => x.Name == email);
        }

        public async Task<bool> ChecaSeFuncionarioExisteAtivo(string email)
        {
            return await context.Funcionarios.AnyAsync(x => x.Name == email && x.Ativo);
        }

        public async Task<bool> ChecaSeFuncionarioExisteInativo(string email)
        {
            return await context.Funcionarios.AnyAsync(x => x.Name == email && !x.Ativo);
        }

        public async Task ChecaSeUsuarioAdministrador(string email)
        {
            if (!await context.Funcionarios.AnyAsync(x => x.Name == email && x.IsAdmin && x.Ativo))
                throw new UnauthorizedException("Acesso negado. Usuário não é administrador.");
        }
        public async Task<List<string>> AdministradoresAtivos()
        {
            return await context.Funcionarios
                .Where(x => x.IsAdmin && x.Ativo)
                .Select(x => x.Name)
                .ToListAsync();
        }

        public async Task CriarFuncionario(FuncionarioModel novoFuncionario)
        {
            context.Funcionarios.Add(novoFuncionario);
            await context.SaveChangesAsync();
        }

        public async Task AtualizarUsuario(FuncionarioModel funcionario)
        {
            context.Funcionarios.Update(funcionario);
            await context.SaveChangesAsync();
        }

        public async Task ChecaSeUsuarioExistePorId(int id)
        {
            if (!await context.Funcionarios.AnyAsync(x => x.Id == id))
                throw new NotFoundException("Funcionário não encontrado.");
        }

        public async Task ChecaSeUsuarioExistePorEmail(string email)
        {
            if (!await context.Funcionarios.AnyAsync(x => x.Name == email))
                throw new NotFoundException("Funcionário não encontrado.");
        }

        public async Task<List<string>> BuscarEmailFuncionariosPorIds(List<int> ids)
        {
            return await context.Funcionarios
                .Where(f => ids.Contains(f.Id))
                .Select(f => f.Name)
                .ToListAsync();
        }
    }
}
