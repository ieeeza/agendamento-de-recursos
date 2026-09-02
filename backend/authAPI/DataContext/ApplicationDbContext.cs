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
                .Property(x => x.TokenHash)
                .HasMaxLength(64);

            modelBuilder.Entity<RefreshTokenModel>()
                .HasIndex(x => x.TokenHash)
                .IsUnique();

            modelBuilder.Entity<FuncionarioModel>()
                .Property(x => x.Name)
                .HasMaxLength(320);

            modelBuilder.Entity<FuncionarioModel>()
                .HasIndex(x => x.Name)
                .IsUnique();

            modelBuilder.Entity<SalaModel>()
                .Property(x => x.SalaName)
                .HasMaxLength(100);

            modelBuilder.Entity<SalaModel>()
                .HasIndex(x => x.SalaName)
                .IsUnique();

            modelBuilder.Entity<NotebooksModel>()
                .Property(x => x.Patrimonio)
                .HasMaxLength(100);

            modelBuilder.Entity<NotebooksModel>()
                .HasIndex(x => x.Patrimonio)
                .IsUnique()
                .HasFilter("[Patrimonio] IS NOT NULL");

            modelBuilder.Entity<DispositivosDiversosModel>()
                .Property(x => x.Patrimonio)
                .HasMaxLength(100);

            modelBuilder.Entity<DispositivosDiversosModel>()
                .HasIndex(x => x.Patrimonio)
                .IsUnique();

            modelBuilder.Entity<AgendamentosModel>()
                .Property(x => x.SalaName)
                .HasMaxLength(100);

            modelBuilder.Entity<AgendamentosModel>()
                .Property(x => x.FuncionarioName)
                .HasMaxLength(320);

            modelBuilder.Entity<AgendamentosModel>()
                .HasIndex(x => new { x.SalaName, x.Data, x.Ativo, x.HorarioInicio, x.HorarioTermino });

            modelBuilder.Entity<AgendamentosModel>()
                .HasIndex(x => new { x.FuncionarioName, x.Ativo, x.Data });

            modelBuilder.Entity<AgendamentosNotebooksModel>()
                .Property(x => x.NotebookPatrimonio)
                .HasMaxLength(100);

            modelBuilder.Entity<AgendamentosNotebooksModel>()
                .Property(x => x.FuncionarioName)
                .HasMaxLength(320);

            modelBuilder.Entity<AgendamentosNotebooksModel>()
                .HasIndex(x => new { x.NotebookPatrimonio, x.Ativo, x.Data, x.DataEntrega });

            modelBuilder.Entity<AgendamentosNotebooksModel>()
                .HasIndex(x => new { x.FuncionarioName, x.Ativo, x.Data });

            modelBuilder.Entity<AgendamentosDispositivosDiversosModel>()
                .Property(x => x.Patrimonio)
                .HasMaxLength(100);

            modelBuilder.Entity<AgendamentosDispositivosDiversosModel>()
                .Property(x => x.EmailFuncionario)
                .HasMaxLength(320);

            modelBuilder.Entity<AgendamentosDispositivosDiversosModel>()
                .HasIndex(x => new { x.Patrimonio, x.Data, x.Ativo, x.HorarioInicio, x.HorarioFim });

            modelBuilder.Entity<AgendamentosDispositivosDiversosModel>()
                .HasIndex(x => new { x.EmailFuncionario, x.Ativo, x.Data });

            modelBuilder.Entity<DiasBloqueadosModel>()
                .HasIndex(x => new { x.NomeSala, x.Ativo, x.Data, x.DataFim });

            modelBuilder.Entity<TokensModel>()
                .Property(x => x.Token)
                .HasMaxLength(64);

            modelBuilder.Entity<TokensModel>()
                .HasIndex(x => new { x.UserId, x.Purpose, x.IsExpired, x.Id });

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
