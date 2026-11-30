using BancoAula.Api.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace BancoAula.Api.Data;

public class BancoContext : DbContext
{
    public BancoContext(DbContextOptions<BancoContext> options) : base(options)
    {
    }

    public DbSet<Agencia> Agencias => Set<Agencia>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Conta> Contas => Set<Conta>();
    public DbSet<Transacao> Transacoes => Set<Transacao>();
    public DbSet<Emprestimo> Emprestimos => Set<Emprestimo>();
    public DbSet<Parcela> Parcelas => Set<Parcela>();
    public DbSet<Cartao> Cartoes => Set<Cartao>();
    public DbSet<CompraCartao> ComprasCartao => Set<CompraCartao>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        // todo decimal do modelo vira DECIMAL(12,2) e todo enum é gravado como texto
        configurationBuilder.Properties<decimal>().HavePrecision(12, 2);
        configurationBuilder.Properties<Enum>().HaveConversion<string>().HaveMaxLength(30);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Agencia>(agencia =>
        {
            agencia.Property(a => a.Nome).HasMaxLength(100);
            agencia.Property(a => a.Cidade).HasMaxLength(60);
        });

        modelBuilder.Entity<Cliente>(cliente =>
        {
            cliente.Property(c => c.Nome).HasMaxLength(100);
            cliente.Property(c => c.Cpf).HasMaxLength(11).IsFixedLength();
            cliente.Property(c => c.Email).HasMaxLength(100);
            cliente.Property(c => c.Cidade).HasMaxLength(60);
            cliente.HasIndex(c => c.Cpf).IsUnique();
        });

        modelBuilder.Entity<Conta>(conta =>
        {
            conta.Property(c => c.Numero).HasMaxLength(20);
            conta.HasIndex(c => c.Numero).IsUnique();

            // se duas operações alterarem a mesma conta ao mesmo tempo, a segunda falha
            // com DbUpdateConcurrencyException em vez de sobrescrever o saldo
            conta.Property(c => c.RowVersion).IsRowVersion();

            conta.HasOne(c => c.Cliente)
                .WithMany(cl => cl.Contas)
                .HasForeignKey(c => c.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);

            conta.HasOne(c => c.Agencia)
                .WithMany(a => a.Contas)
                .HasForeignKey(c => c.AgenciaId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Transacao>(transacao =>
        {
            transacao.Property(t => t.Descricao).HasMaxLength(200);

            transacao.HasOne(t => t.Conta)
                .WithMany(c => c.Transacoes)
                .HasForeignKey(t => t.ContaId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Emprestimo>(emprestimo =>
        {
            // a taxa não é valor monetário: 0,0200 precisa de 4 casas decimais
            emprestimo.Property(e => e.TaxaJurosMensal).HasPrecision(5, 4);
            emprestimo.Property(e => e.MotivoRecusa).HasMaxLength(300);

            emprestimo.HasOne(e => e.Cliente)
                .WithMany(c => c.Emprestimos)
                .HasForeignKey(e => e.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);

            emprestimo.HasOne(e => e.Conta)
                .WithMany(c => c.Emprestimos)
                .HasForeignKey(e => e.ContaId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Parcela>(parcela =>
        {
            parcela.HasIndex(p => new { p.EmprestimoId, p.Numero }).IsUnique();

            parcela.HasOne(p => p.Emprestimo)
                .WithMany(e => e.Parcelas)
                .HasForeignKey(p => p.EmprestimoId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Cartao>(cartao =>
        {
            cartao.Property(c => c.Numero).HasMaxLength(16).IsFixedLength();
            cartao.HasIndex(c => c.Numero).IsUnique();
            cartao.Property(c => c.NomeImpresso).HasMaxLength(60);
            cartao.Property(c => c.RowVersion).IsRowVersion();

            cartao.HasOne(c => c.Conta)
                .WithMany(c => c.Cartoes)
                .HasForeignKey(c => c.ContaId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<CompraCartao>(compra =>
        {
            compra.Property(c => c.Descricao).HasMaxLength(200);

            compra.HasOne(c => c.Cartao)
                .WithMany(c => c.Compras)
                .HasForeignKey(c => c.CartaoId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        SeedData.Popular(modelBuilder);
    }
}
