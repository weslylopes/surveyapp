using Microsoft.EntityFrameworkCore;
using Moderno.Backend.Domain.Entities;
using Moderno.Backend.Domain.Interfaces;

namespace Moderno.Backend.Domain.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options, ITenantContext tenant)
    : DbContext(options)
{
    // ── Entidades legadas ──────────────────────────────────────────────────────
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Filial> Filiais => Set<Filial>();
    public DbSet<Funcao> Funcoes => Set<Funcao>();
    public DbSet<Funcionario> Funcionarios => Set<Funcionario>();
    public DbSet<MLogin> Logins => Set<MLogin>();
    public DbSet<Ordem> Ordens => Set<Ordem>();
    public DbSet<Pergunta> Perguntas => Set<Pergunta>();
    public DbSet<Principal> Principais => Set<Principal>();
    public DbSet<Produto> Produtos => Set<Produto>();
    public DbSet<Promocao> Promocoes => Set<Promocao>();
    public DbSet<TipoStep> TipoSteps => Set<TipoStep>();
    public DbSet<Sorteio> Sorteios => Set<Sorteio>();
    public DbSet<ParticipanteSorteio> ParticipantesSorteio => Set<ParticipanteSorteio>();

    // ── Entidades de Pesquisa (multi-tenant nativas) ───────────────────────────
    public DbSet<Pesquisa> Pesquisas => Set<Pesquisa>();
    public DbSet<PesquisaOrdem> PesquisaOrdens => Set<PesquisaOrdem>();
    public DbSet<ConfiguracaoPesquisaFilial> ConfiguracoesPesquisaFilial => Set<ConfiguracaoPesquisaFilial>();
    public DbSet<ResultadoPesquisa> ResultadosPesquisa => Set<ResultadoPesquisa>();
    public DbSet<RespostaPesquisa> RespostasPesquisa => Set<RespostaPesquisa>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ── Delete behavior global ─────────────────────────────────────────────
        foreach (var foreignKey in modelBuilder.Model
                     .GetEntityTypes()
                     .SelectMany(e => e.GetForeignKeys()))
        {
            foreignKey.DeleteBehavior = DeleteBehavior.NoAction;
        }

        ConfigurarCadastros(modelBuilder);

        // ── Fluent API — entidades de pesquisa ────────────────────────────────
        ConfigurarPesquisa(modelBuilder);
        ConfigurarResultados(modelBuilder);
        ConfigurarSorteio(modelBuilder);

        // ── Global Query Filters — Tenant Isolation ───────────────────────────
        // DEVELOPER: sem filtro. MATRIZ: filtra por IdCliente. FILIAL/AVALIACAO: filtra por IdFilial.
        AplicarFiltrosTenant(modelBuilder);
    }

    private static void ConfigurarCadastros(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Funcionario>(e =>
        {
            e.HasOne(f => f.Tipo)
             .WithMany()
             .HasForeignKey(f => f.IdTipo)
             .IsRequired(false);
        });

        modelBuilder.Entity<Funcao>(e =>
        {
            e.HasIndex(f => new { f.IdFilial, f.Contexto });
        });

        modelBuilder.Entity<Produto>(e =>
        {
            e.HasOne(p => p.Tipo)
             .WithMany()
             .HasForeignKey(p => p.IdTipo)
             .IsRequired(false);
        });

        modelBuilder.Entity<Pergunta>(e =>
        {
            e.HasOne(p => p.TipoStep)
             .WithMany()
             .HasForeignKey(p => p.IdTipoStep);
        });

        modelBuilder.Entity<TipoStep>(e =>
        {
            e.HasIndex(t => t.Codigo).IsUnique();
        });
    }

    private static void ConfigurarPesquisa(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Pesquisa>(e =>
        {
            e.HasIndex(p => p.QrCodeGuid).IsUnique();
            e.HasIndex(p => new { p.IdCliente, p.IdFilial });
            e.HasIndex(p => new { p.DataInicio, p.DataFim });
            e.HasIndex(p => p.Ativa);

            e.HasOne(p => p.Cliente)
             .WithMany()
             .HasForeignKey(p => p.IdCliente);

            e.HasOne(p => p.Filial)
             .WithMany()
             .HasForeignKey(p => p.IdFilial)
             .IsRequired(false);

            e.HasMany(p => p.Ordens)
             .WithOne(o => o.Pesquisa)
             .HasForeignKey(o => o.IdPesquisa);

            e.HasMany(p => p.ConfiguracoesFiliais)
             .WithOne(c => c.Pesquisa)
             .HasForeignKey(c => c.IdPesquisa);

            e.HasMany(p => p.Resultados)
             .WithOne(r => r.Pesquisa)
             .HasForeignKey(r => r.IdPesquisa);
        });

        modelBuilder.Entity<PesquisaOrdem>(e =>
        {
            e.HasIndex(o => new { o.IdPesquisa, o.Sequencia }).IsUnique();
              e.HasIndex(o => o.IdTipoStep);

            e.HasOne(o => o.Pergunta)
             .WithMany()
             .HasForeignKey(o => o.IdPergunta);

              e.HasOne(o => o.TipoStep)
               .WithMany()
               .HasForeignKey(o => o.IdTipoStep);

              e.HasOne(o => o.Sorteio)
               .WithMany()
               .HasForeignKey(o => o.IdSorteio)
               .IsRequired(false);
        });

        modelBuilder.Entity<ConfiguracaoPesquisaFilial>(e =>
        {
            // Uma Filial tem no máximo uma configuração ativa por Pesquisa
            e.HasIndex(c => new { c.IdFilial, c.IdPesquisa }).IsUnique();

            e.HasOne(c => c.Filial)
             .WithMany()
             .HasForeignKey(c => c.IdFilial);
        });
    }

    private static void ConfigurarResultados(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ResultadoPesquisa>(e =>
        {
            // Índices para performance em alto volume (QR Code)
            e.HasIndex(r => r.IdPesquisa);
            e.HasIndex(r => new { r.IdFilial, r.DataInicio });
            e.HasIndex(r => r.Status);

            e.HasOne(r => r.Cliente)
             .WithMany()
             .HasForeignKey(r => r.IdCliente);

            e.HasOne(r => r.Filial)
             .WithMany()
             .HasForeignKey(r => r.IdFilial);

            e.HasMany(r => r.Respostas)
             .WithOne(rp => rp.Resultado)
             .HasForeignKey(rp => rp.IdResultado);
        });

        modelBuilder.Entity<RespostaPesquisa>(e =>
        {
            // Índices críticos para analytics e relatórios
            e.HasIndex(r => r.IdResultado);
            e.HasIndex(r => r.IdPergunta);
            e.HasIndex(r => new { r.IdResultado, r.IdPergunta }).IsUnique();

            e.HasOne(r => r.Pergunta)
             .WithMany()
             .HasForeignKey(r => r.IdPergunta);

            e.HasOne(r => r.PesquisaOrdem)
             .WithMany()
             .HasForeignKey(r => r.IdPesquisaOrdem);

            e.HasOne(r => r.Pessoa)
             .WithMany()
             .HasForeignKey(r => r.IdPessoa)
             .IsRequired(false);

            e.HasOne(r => r.Produto)
             .WithMany()
             .HasForeignKey(r => r.IdProduto)
             .IsRequired(false);
        });
    }

    private static void ConfigurarSorteio(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Sorteio>(e =>
        {
            e.HasOne(s => s.Cliente)
             .WithMany()
             .HasForeignKey(s => s.IdCliente);

            e.HasOne(s => s.Filial)
             .WithMany()
             .HasForeignKey(s => s.IdFilial);
        });

        modelBuilder.Entity<ParticipanteSorteio>(e =>
        {
            e.HasOne(p => p.Sorteio)
             .WithMany()
             .HasForeignKey(p => p.IdSorteio);

            e.HasOne(p => p.Pesquisa)
             .WithMany()
             .HasForeignKey(p => p.IdPesquisa);

            e.HasOne(p => p.Filial)
             .WithMany()
             .HasForeignKey(p => p.IdFilial);

            e.HasOne(p => p.Resultado)
             .WithMany()
             .HasForeignKey(p => p.IdResultado);
        });
    }

    private void AplicarFiltrosTenant(ModelBuilder modelBuilder)
    {
        // Sem filtro para DEVELOPER — acesso total ao sistema
        if (tenant.IsAdmin) return;

        if (tenant.IdFilial.HasValue)
        {
            // Perfil FILIAL ou AVALIACAO: isola dados por Filial (mais restritivo)
            int filialId = tenant.IdFilial.Value;

            modelBuilder.Entity<Filial>()
                .HasQueryFilter(f => f.IdFilial == filialId);

            modelBuilder.Entity<Funcionario>()
                .HasQueryFilter(f => f.IdFilial == filialId);

            modelBuilder.Entity<Funcao>()
                .HasQueryFilter(f => f.IdFilial == filialId);

            modelBuilder.Entity<Produto>()
                .HasQueryFilter(p => p.IdFilial == filialId && !p.Deletado);

            modelBuilder.Entity<Sorteio>()
                .HasQueryFilter(s => s.IdFilial == filialId);

            modelBuilder.Entity<ParticipanteSorteio>()
                .HasQueryFilter(s => s.IdFilial == filialId);

            modelBuilder.Entity<Pergunta>()
                .HasQueryFilter(p => p.IdFilial == filialId);

            modelBuilder.Entity<Ordem>()
                .HasQueryFilter(o => o.IdFilial == filialId);

            modelBuilder.Entity<Pesquisa>()
                .HasQueryFilter(p => p.IdFilial == filialId || p.IdFilial == null);

            modelBuilder.Entity<ConfiguracaoPesquisaFilial>()
                .HasQueryFilter(c => c.IdFilial == filialId);

            modelBuilder.Entity<ResultadoPesquisa>()
                .HasQueryFilter(r => r.IdFilial == filialId);
        }
        else if (tenant.IdCliente.HasValue)
        {
            // Perfil MATRIZ: isola dados por Empresa (Cliente)
            int clienteId = tenant.IdCliente.Value;

            modelBuilder.Entity<Filial>()
                .HasQueryFilter(f => f.IdCliente == clienteId);

            modelBuilder.Entity<Funcionario>()
                .HasQueryFilter(f => f.IdCliente == clienteId);

            modelBuilder.Entity<Funcao>()
                .HasQueryFilter(f => f.IdCliente == clienteId);

            modelBuilder.Entity<Produto>()
                .HasQueryFilter(p => p.IdCliente == clienteId && !p.Deletado);

            modelBuilder.Entity<Sorteio>()
                .HasQueryFilter(s => s.IdCliente == clienteId);

            modelBuilder.Entity<Pesquisa>()
                .HasQueryFilter(p => p.IdCliente == clienteId);

            modelBuilder.Entity<ResultadoPesquisa>()
                .HasQueryFilter(r => r.IdCliente == clienteId);

            modelBuilder.Entity<Principal>()
                .HasQueryFilter(p => p.IdCliente == clienteId);

            modelBuilder.Entity<Promocao>()
                .HasQueryFilter(p => p.IdCliente == clienteId);
        }
    }
}
