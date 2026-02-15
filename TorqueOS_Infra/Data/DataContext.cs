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

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            #region Clientes
            modelBuilder.Entity<Clientes>(entity =>
            {
                entity.ToTable("Cliente");

                entity.HasKey(p => new { p.ID_Cliente, p.Nome, p.Contato });

                entity.Property(p => p.Nome)
                      .IsRequired();
                entity.Property(p => p.Contato)
                      .IsRequired();
            });
            #endregion
        }
    }
}
