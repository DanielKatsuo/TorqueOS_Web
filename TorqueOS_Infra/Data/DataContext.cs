using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TorqueOS_Domain.Entities;

namespace TorqueOS_Infra.Data
{
    public class DataContext(DbContextOptions<DataContext> options) : DbContext(options)
    {
        public DbSet<Acessos> Acesso { get; set; }
        public DbSet<Clientes> Cliente { get; set; }
        public DbSet<Veiculos> Veiculo { get; set; }
        public DbSet<Servicos> Servico { get; set; }
        public DbSet<Usuarios> Usuario { get; set; }
        public DbSet<ItensServico> ItemServico { get; set; }
        public DbSet<LancamentosFinanceiros> LancamentoFinanceiro { get; set; }
        public DbSet<Pecas> Peca { get; set; }
        public DbSet<MovimentacoesEstoque> MovimentacaoEstoque { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            #region Clientes
            modelBuilder.Entity<Clientes>(entity =>
            {
                entity.ToTable("Cliente");
                entity.HasKey(p => p.ID_Cliente);
                entity.Property(p => p.Nome).IsRequired();
                entity.Property(p => p.Contato).IsRequired();
            });
            #endregion

            #region Usuarios
            modelBuilder.Entity<Usuarios>(entity =>
            {
                entity.ToTable("Usuario");
                entity.HasKey(u => u.ID_Usuario);
                entity.Property(u => u.Email).IsRequired().HasMaxLength(150);
                entity.HasIndex(u => u.Email).IsUnique();
                entity.Property(u => u.Nome).IsRequired().HasMaxLength(100);
                entity.Property(u => u.SenhaHash).IsRequired();
            });
            #endregion

            #region Acessos
            modelBuilder.Entity<Acessos>(entity =>
            {
                entity.ToTable("Acesso");
                entity.HasKey(a => a.ID_Acesso);
                entity.HasOne(a => a.ID_Usuario)
                      .WithMany()
                      .IsRequired(false)
                      .OnDelete(DeleteBehavior.SetNull);
            });
            #endregion

            #region LancamentosFinanceiros
            modelBuilder.Entity<LancamentosFinanceiros>(entity =>
            {
                entity.ToTable("LancamentoFinanceiro");
                entity.HasKey(l => l.ID_Lancamento);
                entity.Property(l => l.Descricao).IsRequired().HasMaxLength(200);
                entity.Property(l => l.Valor).HasColumnType("decimal(18,2)").IsRequired();
                entity.Property(l => l.Categoria).HasMaxLength(100);
                entity.Property(l => l.Observacoes).HasMaxLength(500);

                entity.HasOne(l => l.Servico)
                      .WithMany()
                      .HasForeignKey(l => l.ID_Servico)
                      .IsRequired(false)
                      .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(l => l.Cliente)
                      .WithMany()
                      .HasForeignKey(l => l.ID_Cliente)
                      .IsRequired(false)
                      .OnDelete(DeleteBehavior.SetNull);
            });
            #endregion

            #region Pecas
            modelBuilder.Entity<Pecas>(entity =>
            {
                entity.ToTable("Peca");
                entity.HasKey(p => p.ID_Peca);
                entity.Property(p => p.CodigoSKU).IsRequired().HasMaxLength(50);
                entity.HasIndex(p => p.CodigoSKU);
                entity.Property(p => p.Nome).IsRequired().HasMaxLength(150);
                entity.Property(p => p.Categoria).IsRequired().HasMaxLength(50);
                entity.Property(p => p.UnidadeMedida).HasMaxLength(10).HasDefaultValue("UN");
                entity.Property(p => p.QuantidadeAtual).HasColumnType("decimal(18,2)").HasDefaultValue(0m);
                entity.Property(p => p.QuantidadeMinima).HasColumnType("decimal(18,2)").HasDefaultValue(1m);
                entity.Property(p => p.PrecoCusto).HasColumnType("decimal(18,2)").HasDefaultValue(0m);
                entity.Property(p => p.PrecoVenda).HasColumnType("decimal(18,2)").HasDefaultValue(0m);
            });
            #endregion

            #region MovimentacoesEstoque
            modelBuilder.Entity<MovimentacoesEstoque>(entity =>
            {
                entity.ToTable("MovimentacaoEstoque");
                entity.HasKey(m => m.ID_Movimentacao);
                entity.Property(m => m.Quantidade).HasColumnType("decimal(18,2)").IsRequired();
                entity.Property(m => m.SaldoAnterior).HasColumnType("decimal(18,2)").IsRequired();
                entity.Property(m => m.SaldoPosterior).HasColumnType("decimal(18,2)").IsRequired();
                entity.Property(m => m.Observacao).HasMaxLength(255);

                entity.HasOne(m => m.Peca)
                      .WithMany()
                      .HasForeignKey(m => m.ID_Peca)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(m => m.Servico)
                      .WithMany()
                      .HasForeignKey(m => m.ID_Servico)
                      .IsRequired(false)
                      .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(m => m.Usuario)
                      .WithMany()
                      .HasForeignKey(m => m.ID_Usuario)
                      .IsRequired(false)
                      .OnDelete(DeleteBehavior.SetNull);
            });
            #endregion

            #region ItensServico
            modelBuilder.Entity<ItensServico>(entity =>
            {
                entity.ToTable("ItemServico");
                entity.HasKey(i => i.ID_ItemServico);
                entity.HasOne(i => i.Peca)
                      .WithMany()
                      .HasForeignKey(i => i.ID_Peca)
                      .IsRequired(false)
                      .OnDelete(DeleteBehavior.SetNull);
            });
            #endregion

            #region Servicos
            modelBuilder.Entity<Servicos>(entity =>
            {
                entity.ToTable("Servico");
                entity.HasKey(s => s.ID_Servico);
                entity.Property(s => s.Desconto).HasColumnType("decimal(18,2)").HasDefaultValue(0m);
                entity.Property(s => s.DefeitoReclamado).HasMaxLength(1000);
                entity.Property(s => s.Diagnostico).HasMaxLength(1000);
            });
            #endregion
        }
    }
}