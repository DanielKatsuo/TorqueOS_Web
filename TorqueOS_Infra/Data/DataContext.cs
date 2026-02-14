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
    }
}
