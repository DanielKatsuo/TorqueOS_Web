using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;
using TorqueOS_Domain.Entities;
using TorqueOS_Domain.Interfaces.Services;

namespace TorqueOS_Infra.Data
{
    public class DataContext(
        DbContextOptions<DataContext> options,
        ITenantProvider? tenantProvider = null) : DbContext(options)
    {
        private readonly ITenantProvider? _tenantProvider = tenantProvider;
        private int? CurrentEmpresaId => _tenantProvider?.EmpresaId;

        public DbSet<Empresa> Empresa { get; set; }
        public DbSet<UsuarioPermissao> UsuarioPermissao { get; set; }
        public DbSet<Acessos> Acesso { get; set; }
        public DbSet<Clientes> Cliente { get; set; }
        public DbSet<Veiculos> Veiculo { get; set; }
        public DbSet<Servicos> Servico { get; set; }
        public DbSet<Usuarios> Usuario { get; set; }
        public DbSet<ItensServico> ItemServico { get; set; }
        public DbSet<LancamentosFinanceiros> LancamentoFinanceiro { get; set; }
        public DbSet<Pecas> Peca { get; set; }
        public DbSet<CategoriaPeca> CategoriaPeca { get; set; }
        public DbSet<MovimentacoesEstoque> MovimentacaoEstoque { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            #region Empresa
            modelBuilder.Entity<Empresa>(entity =>
            {
                entity.ToTable("Empresa");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.NomeFantasia).IsRequired().HasMaxLength(150);
                entity.Property(e => e.RazaoSocial).HasMaxLength(200);
                entity.Property(e => e.CNPJ).HasMaxLength(20);
                entity.HasIndex(e => e.CNPJ);
                entity.Property(e => e.Telefone).HasMaxLength(30);
                entity.Property(e => e.Email).HasMaxLength(150);
                entity.Property(e => e.Endereco).HasMaxLength(250);
                entity.Property(e => e.Cidade).HasMaxLength(100);
                entity.Property(e => e.Estado).HasMaxLength(2);
                entity.Property(e => e.CEP).HasMaxLength(12);
                entity.Property(e => e.LogoUrl).HasColumnType("text");
                entity.Property(e => e.TermoGarantiaPadrao).HasMaxLength(2000);
                entity.Property(e => e.Ativo).HasDefaultValue(true);
            });
            #endregion

            #region UsuarioPermissao
            modelBuilder.Entity<UsuarioPermissao>(entity =>
            {
                entity.ToTable("UsuarioPermissao");
                entity.HasKey(p => p.Id);
                entity.Property(p => p.EmpresaId).IsRequired();
                entity.HasIndex(p => p.EmpresaId);
                entity.HasIndex(p => new { p.UsuarioId, p.Modulo }).IsUnique();

                entity.HasOne(p => p.Usuario)
                      .WithMany(u => u.Permissoes)
                      .HasForeignKey(p => p.UsuarioId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(p => p.Empresa)
                      .WithMany()
                      .HasForeignKey(p => p.EmpresaId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasQueryFilter(p => CurrentEmpresaId.HasValue && p.EmpresaId == CurrentEmpresaId.Value);
            });
            #endregion

            #region Clientes
            modelBuilder.Entity<Clientes>(entity =>
            {
                entity.ToTable("Cliente");
                entity.HasKey(p => p.ID_Cliente);
                entity.Property(p => p.EmpresaId).IsRequired();
                entity.HasIndex(p => p.EmpresaId);
                entity.Property(p => p.Nome).IsRequired();
                entity.Property(p => p.Contato).IsRequired();

                entity.HasOne(p => p.Empresa)
                      .WithMany()
                      .HasForeignKey(p => p.EmpresaId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasQueryFilter(p => CurrentEmpresaId.HasValue && p.EmpresaId == CurrentEmpresaId.Value);
            });
            #endregion

            #region Veiculos
            modelBuilder.Entity<Veiculos>(entity =>
            {
                entity.ToTable("Veiculo");
                entity.HasKey(v => v.ID_Veiculo);
                entity.Property(v => v.EmpresaId).IsRequired();
                entity.HasIndex(v => v.EmpresaId);

                entity.HasOne(v => v.Empresa)
                      .WithMany()
                      .HasForeignKey(v => v.EmpresaId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasQueryFilter(v => CurrentEmpresaId.HasValue && v.EmpresaId == CurrentEmpresaId.Value);
            });
            #endregion

            #region Usuarios
            modelBuilder.Entity<Usuarios>(entity =>
            {
                entity.ToTable("Usuario");
                entity.HasKey(u => u.ID_Usuario);
                entity.Property(u => u.EmpresaId).IsRequired();
                entity.HasIndex(u => u.EmpresaId);
                entity.Property(u => u.Email).IsRequired().HasMaxLength(150);
                entity.HasIndex(u => u.Email).IsUnique();
                entity.Property(u => u.Nome).IsRequired().HasMaxLength(100);
                entity.Property(u => u.SenhaHash).IsRequired();
                entity.Property(u => u.IsDono).HasDefaultValue(false);

                entity.HasOne(u => u.Empresa)
                      .WithMany()
                      .HasForeignKey(u => u.EmpresaId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasQueryFilter(u => CurrentEmpresaId.HasValue && u.EmpresaId == CurrentEmpresaId.Value);
            });
            #endregion

            #region Acessos
            modelBuilder.Entity<Acessos>(entity =>
            {
                entity.ToTable("Acesso");
                entity.HasKey(a => a.ID_Acesso);
                entity.Property(a => a.EmpresaId).IsRequired();
                entity.HasIndex(a => a.EmpresaId);

                entity.HasOne(a => a.Empresa)
                      .WithMany()
                      .HasForeignKey(a => a.EmpresaId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(a => a.ID_Usuario)
                      .WithMany()
                      .IsRequired(false)
                      .OnDelete(DeleteBehavior.SetNull);

                entity.HasQueryFilter(a => CurrentEmpresaId.HasValue && a.EmpresaId == CurrentEmpresaId.Value);
            });
            #endregion

            #region LancamentosFinanceiros
            modelBuilder.Entity<LancamentosFinanceiros>(entity =>
            {
                entity.ToTable("LancamentoFinanceiro");
                entity.HasKey(l => l.ID_Lancamento);
                entity.Property(l => l.EmpresaId).IsRequired();
                entity.HasIndex(l => l.EmpresaId);
                entity.Property(l => l.Descricao).IsRequired().HasMaxLength(200);
                entity.Property(l => l.Valor).HasColumnType("decimal(18,2)").IsRequired();
                entity.Property(l => l.Categoria).HasMaxLength(100);
                entity.Property(l => l.Observacoes).HasMaxLength(500);

                entity.HasOne(l => l.Empresa)
                      .WithMany()
                      .HasForeignKey(l => l.EmpresaId)
                      .OnDelete(DeleteBehavior.Restrict);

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

                entity.HasOne(l => l.MovimentacaoEstoque)
                      .WithMany()
                      .HasForeignKey(l => l.ID_MovimentacaoEstoque)
                      .IsRequired(false)
                      .OnDelete(DeleteBehavior.SetNull);

                entity.HasIndex(l => l.ID_MovimentacaoEstoque);

                entity.HasQueryFilter(l => CurrentEmpresaId.HasValue && l.EmpresaId == CurrentEmpresaId.Value);
            });
            #endregion

            #region Pecas
            modelBuilder.Entity<Pecas>(entity =>
            {
                entity.ToTable("Peca");
                entity.HasKey(p => p.ID_Peca);
                entity.Property(p => p.EmpresaId).IsRequired();
                entity.HasIndex(p => p.EmpresaId);
                entity.Property(p => p.CodigoSKU).IsRequired().HasMaxLength(50);
                entity.HasIndex(p => new { p.EmpresaId, p.CodigoSKU });
                entity.Property(p => p.Nome).IsRequired().HasMaxLength(150);
                entity.Property(p => p.Categoria).IsRequired().HasMaxLength(50);
                entity.Property(p => p.UnidadeMedida).HasMaxLength(10).HasDefaultValue("UN");
                entity.Property(p => p.QuantidadeAtual).HasColumnType("decimal(18,2)").HasDefaultValue(0m);
                entity.Property(p => p.QuantidadeMinima).HasColumnType("decimal(18,2)").HasDefaultValue(1m);
                entity.Property(p => p.PrecoCusto).HasColumnType("decimal(18,2)").HasDefaultValue(0m);
                entity.Property(p => p.PrecoVenda).HasColumnType("decimal(18,2)").HasDefaultValue(0m);

                entity.HasOne(p => p.Empresa)
                      .WithMany()
                      .HasForeignKey(p => p.EmpresaId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasQueryFilter(p => CurrentEmpresaId.HasValue && p.EmpresaId == CurrentEmpresaId.Value);
            });
            #endregion

            #region CategoriaPeca
            modelBuilder.Entity<CategoriaPeca>(entity =>
            {
                entity.ToTable("CategoriaPeca");
                entity.HasKey(c => c.ID_Categoria);
                entity.Property(c => c.EmpresaId).IsRequired();
                entity.HasIndex(c => c.EmpresaId);
                entity.Property(c => c.Nome).IsRequired().HasMaxLength(60);
                entity.HasIndex(c => new { c.EmpresaId, c.Nome }).IsUnique();
                entity.Property(c => c.Ativo).HasDefaultValue(true);

                entity.HasOne(c => c.Empresa)
                      .WithMany()
                      .HasForeignKey(c => c.EmpresaId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasQueryFilter(c => CurrentEmpresaId.HasValue && c.EmpresaId == CurrentEmpresaId.Value);
            });
            #endregion

            #region MovimentacoesEstoque
            modelBuilder.Entity<MovimentacoesEstoque>(entity =>
            {
                entity.ToTable("MovimentacaoEstoque");
                entity.HasKey(m => m.ID_Movimentacao);
                entity.Property(m => m.EmpresaId).IsRequired();
                entity.HasIndex(m => m.EmpresaId);
                entity.Property(m => m.Quantidade).HasColumnType("decimal(18,2)").IsRequired();
                entity.Property(m => m.SaldoAnterior).HasColumnType("decimal(18,2)").IsRequired();
                entity.Property(m => m.SaldoPosterior).HasColumnType("decimal(18,2)").IsRequired();
                entity.Property(m => m.Observacao).HasMaxLength(255);

                entity.HasOne(m => m.Empresa)
                      .WithMany()
                      .HasForeignKey(m => m.EmpresaId)
                      .OnDelete(DeleteBehavior.Restrict);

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

                entity.HasQueryFilter(m => CurrentEmpresaId.HasValue && m.EmpresaId == CurrentEmpresaId.Value);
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

                entity.HasQueryFilter(i => i.ID_Servico != null && CurrentEmpresaId.HasValue && i.ID_Servico.EmpresaId == CurrentEmpresaId.Value);
            });
            #endregion

            #region Servicos
            modelBuilder.Entity<Servicos>(entity =>
            {
                entity.ToTable("Servico");
                entity.HasKey(s => s.ID_Servico);
                entity.Property(s => s.EmpresaId).IsRequired();
                entity.HasIndex(s => s.EmpresaId);
                entity.Property(s => s.Desconto).HasColumnType("decimal(18,2)").HasDefaultValue(0m);
                entity.Property(s => s.DefeitoReclamado).HasMaxLength(1000);
                entity.Property(s => s.Diagnostico).HasMaxLength(1000);

                entity.HasOne(s => s.Empresa)
                      .WithMany()
                      .HasForeignKey(s => s.EmpresaId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasQueryFilter(s => CurrentEmpresaId.HasValue && s.EmpresaId == CurrentEmpresaId.Value);
            });
            #endregion
        }

        public override int SaveChanges(bool acceptAllChangesOnSuccess)
        {
            AplicarRegrasMultiTenant();
            return base.SaveChanges(acceptAllChangesOnSuccess);
        }

        public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
        {
            AplicarRegrasMultiTenant();
            return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        }

        private void AplicarRegrasMultiTenant()
        {
            var tenantId = CurrentEmpresaId;

            foreach (var entry in ChangeTracker.Entries<ITenantEntity>())
            {
                if (entry.State == EntityState.Added)
                {
                    if (entry.Entity.EmpresaId <= 0)
                    {
                        if (!tenantId.HasValue || tenantId.Value <= 0)
                        {
                            throw new InvalidOperationException(
                                $"Não é possível inserir '{entry.Entity.GetType().Name}' sem um EmpresaId válido.");
                        }
                        entry.Entity.EmpresaId = tenantId.Value;
                    }
                    else if (tenantId.HasValue && tenantId.Value > 0 && entry.Entity.EmpresaId != tenantId.Value)
                    {
                        throw new UnauthorizedAccessException(
                            "Violação de isolamento multi-tenant: tentativa de inserir registro em outra empresa.");
                    }
                }
                else if (entry.State == EntityState.Modified)
                {
                    var prop = entry.Property(nameof(ITenantEntity.EmpresaId));
                    if (prop.IsModified && !Equals(prop.OriginalValue, prop.CurrentValue))
                    {
                        throw new UnauthorizedAccessException(
                            "Não é permitido alterar o EmpresaId de um registro existente.");
                    }
                    prop.IsModified = false;
                }
            }
        }
    }
}
