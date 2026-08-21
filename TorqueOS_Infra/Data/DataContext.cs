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
        }
    }
}