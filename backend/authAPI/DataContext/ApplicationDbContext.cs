using authAPI.AgendamentosNotebooks;
using authAPI.AgendamentosNotebooksDesejado;
using authAPI.AgendamentosDispositivosDiversos;
using authAPI.AgendamentosSala;
using authAPI.AgendamentosSalaDesejado;
using authAPI.Alertas;
using authAPI.DiasBloqueados;
using authAPI.DispositivosDiversos;
using authAPI.FuncaoSala.Models;
using authAPI.Funcionario;
using authAPI.FuncionarioFuncoes;
using authAPI.Funcoes;
using authAPI.Notebooks;
using authAPI.RefreshToken;
using authAPI.Sala;
using authAPI.Tokens;
using Microsoft.EntityFrameworkCore;
using authAPI.FuncionarioDados;

namespace authAPI.DataContext
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
    {
        public required DbSet<FuncionarioModel> Funcionarios { get; set; }
        public required DbSet<FuncionarioDadosModel> FuncionarioDados { get; set; }
        public required DbSet<SalaModel> Salas { get; set; }
        public required DbSet<AgendamentosModel> Agendamentos { get; set; }
        public required DbSet<NotebooksModel> Notebooks { get; set; }
        public required DbSet<AgendamentosNotebooksModel> NotebooksAgendamentos { get; set; }
        public required DbSet<AlertasModel> Alertas { get; set; }
        public required DbSet<DiasBloqueadosModel> DiasBloqueados { get; set; }
        public required DbSet<RefreshTokenModel> RefreshTokens { get; set; }
        public required DbSet<AgendamentosSalaDesejadoModel> AgendamentosSalaDesejados { get; set; }
        public required DbSet<AgendamentosNotebooksDesejadoModel> AgendamentosNotebooksDesejados { get; set; }
        public required DbSet<AgendamentosDispositivosDiversosModel> AgendamentosDispositivosDiversos { get; set; }
        public required DbSet<FuncoesModel> Funcoes { get; set; }
        public required DbSet<FuncionarioFuncoesModel> FuncionarioFuncoes { get; set; }
        public DbSet<FuncionarioFuncaoSalaPermissaoModel> FuncionarioFuncaoSalaPermissoes { get; set; }
        public DbSet<FuncionarioFuncaoSalaPermitidaModel> FuncionarioFuncaoSalasPermitidas { get; set; }
        public DbSet<TokensModel> Tokens { get; set; }
        public DbSet<DispositivosDiversosModel> DispositivosDiversos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<AgendamentosNotebooksModel>()
                .ToTable("NotebooksAgendamentos");

            modelBuilder.Entity<RefreshTokenModel>()
                .HasIndex(x => x.TokenHash)
                .IsUnique();

            modelBuilder.Entity<RefreshTokenModel>()
                .HasOne(x => x.ReplacedByToken)
                .WithMany()
                .HasForeignKey(x => x.ReplacedByTokenId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<FuncionarioFuncaoSalaPermissaoModel>()
                .HasOne(x => x.Funcao)
                .WithMany()
                .HasForeignKey(x => x.FuncaoId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<FuncionarioFuncaoSalaPermissaoModel>()
                .HasIndex(x => x.FuncaoId)
                .IsUnique();

            modelBuilder.Entity<FuncionarioFuncaoSalaPermitidaModel>()
                .HasOne(x => x.PermissaoSala)
                .WithMany(x => x.SalasPermitidas)
                .HasForeignKey(x => x.FuncionarioFuncaoSalaPermissaoId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<FuncionarioFuncaoSalaPermitidaModel>()
                .HasIndex(x => new { x.FuncionarioFuncaoSalaPermissaoId, x.SalaId })
                .IsUnique();
        }
    }
}
