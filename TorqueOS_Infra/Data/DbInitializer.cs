using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using TorqueOS_Domain.Entities;
using TorqueOS_Domain.Interfaces.Services;

namespace TorqueOS_Infra.Data
{
    public static class DbInitializer
    {
        public const string TermoGarantiaPadraoTexto =
            "Garantia legal de 90 (noventa) dias para peças e serviços conforme o Art. 26 do CDC.\n" +
            "A garantia não cobre avarias decorrentes de mau uso, acidentes ou intervenção de terceiros.\n" +
            "Veículo inspecionado e liberado mediante teste de rodagem e conferência dos itens descritos.";

        public static async Task SeedAdminAsync(
            DataContext context,
            IPasswordHasherService passwordHasher,
            IConfiguration configuration,
            ILogger? logger = null)
        {
            try
            {
                var empresaPadrao = await context.Empresa
                    .OrderBy(e => e.Id)
                    .FirstOrDefaultAsync();

                if (!await context.Usuario.IgnoreQueryFilters().AnyAsync())
                {
                    var adminEmail = configuration["SeedAdmin:Email"] ?? Environment.GetEnvironmentVariable("SEED_ADMIN_EMAIL");
                    var adminPassword = configuration["SeedAdmin:Password"] ?? Environment.GetEnvironmentVariable("SEED_ADMIN_PASSWORD");

                    if (string.IsNullOrWhiteSpace(adminEmail) || string.IsNullOrWhiteSpace(adminPassword))
                    {
                        logger?.LogWarning("Nenhum usuário encontrado e variáveis SeedAdmin:Email / SeedAdmin:Password não configuradas. Seed de administrador ignorado por segurança.");
                    }
                    else
                    {
                        var strategy = context.Database.CreateExecutionStrategy();
                        await strategy.ExecuteAsync(async () =>
                        {
                            await using var tx = await context.Database.BeginTransactionAsync();

                            if (empresaPadrao == null)
                            {
                                empresaPadrao = new Empresa
                                {
                                    NomeFantasia = configuration["SeedAdmin:EmpresaNome"] ?? "TorqueOS Centro Automotivo",
                                    RazaoSocial = configuration["SeedAdmin:EmpresaRazaoSocial"] ?? "TorqueOS Gestão Automotiva Ltda.",
                                    Email = adminEmail.Trim().ToLower(),
                                    TermoGarantiaPadrao = TermoGarantiaPadraoTexto,
                                    Ativo = true,
                                    DataCriacao = DateTime.UtcNow
                                };
                                await context.Empresa.AddAsync(empresaPadrao);
                                await context.SaveChangesAsync();
                            }

                            var admin = new Usuarios
                            {
                                EmpresaId = empresaPadrao.Id,
                                Nome = "Administrador",
                                Email = adminEmail.Trim().ToLower(),
                                SenhaHash = passwordHasher.HashPassword(adminPassword),
                                Perfil = "Admin",
                                IsDono = true,
                                Ativo = true,
                                DataCadastro = DateTime.UtcNow,
                                SecurityStamp = Guid.NewGuid().ToString("N")
                            };

                            await context.Usuario.AddAsync(admin);
                            await context.SaveChangesAsync();

                            var permissoes = ModuloSistemaHelper.Todos.Select(m => new UsuarioPermissao
                            {
                                UsuarioId = admin.ID_Usuario,
                                EmpresaId = empresaPadrao.Id,
                                Modulo = m,
                                PodeAcessar = true
                            }).ToList();

                            await context.UsuarioPermissao.AddRangeAsync(permissoes);
                            await context.SaveChangesAsync();

                            await tx.CommitAsync();
                        });

                        logger?.LogInformation("Empresa padrão e usuário administrador (Dono) inicial provisionados via configuração segura.");
                    }
                }

                if (empresaPadrao != null && !await context.Peca.IgnoreQueryFilters().AnyAsync())
                {
                    var pecasIniciais = new List<Pecas>
                    {
                        new Pecas
                        {
                            EmpresaId = empresaPadrao.Id,
                            CodigoSKU = "FL-012",
                            Nome = "Filtro de Óleo PH6017",
                            Categoria = "Filtros",
                            UnidadeMedida = "UN",
                            QuantidadeAtual = 2,
                            QuantidadeMinima = 5,
                            PrecoCusto = 18.50m,
                            PrecoVenda = 38.00m,
                            Ativo = true,
                            DataCriacao = DateTime.UtcNow
                        },
                        new Pecas
                        {
                            EmpresaId = empresaPadrao.Id,
                            CodigoSKU = "OL-5W30",
                            Nome = "Óleo Sintético 5W30 (1L)",
                            Categoria = "Lubrificantes",
                            UnidadeMedida = "L",
                            QuantidadeAtual = 24,
                            QuantidadeMinima = 10,
                            PrecoCusto = 28.00m,
                            PrecoVenda = 48.00m,
                            Ativo = true,
                            DataCriacao = DateTime.UtcNow
                        },
                        new Pecas
                        {
                            EmpresaId = empresaPadrao.Id,
                            CodigoSKU = "PS-204",
                            Nome = "Jogo de Pastilhas de Freio Diant.",
                            Categoria = "Freios",
                            UnidadeMedida = "JG",
                            QuantidadeAtual = 0,
                            QuantidadeMinima = 2,
                            PrecoCusto = 75.00m,
                            PrecoVenda = 145.00m,
                            Ativo = true,
                            DataCriacao = DateTime.UtcNow
                        },
                        new Pecas
                        {
                            EmpresaId = empresaPadrao.Id,
                            CodigoSKU = "FL-AR10",
                            Nome = "Filtro de Ar Motor",
                            Categoria = "Filtros",
                            UnidadeMedida = "UN",
                            QuantidadeAtual = 6,
                            QuantidadeMinima = 3,
                            PrecoCusto = 22.00m,
                            PrecoVenda = 45.00m,
                            Ativo = true,
                            DataCriacao = DateTime.UtcNow
                        },
                        new Pecas
                        {
                            EmpresaId = empresaPadrao.Id,
                            CodigoSKU = "VEL-NGK",
                            Nome = "Jogo de Velas de Ignição",
                            Categoria = "Motor",
                            UnidadeMedida = "JG",
                            QuantidadeAtual = 1,
                            QuantidadeMinima = 3,
                            PrecoCusto = 65.00m,
                            PrecoVenda = 130.00m,
                            Ativo = true,
                            DataCriacao = DateTime.UtcNow
                        }
                    };

                    await context.Peca.AddRangeAsync(pecasIniciais);
                    await context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                logger?.LogError(ex, "Erro ao inicializar dados iniciais do banco de dados.");
            }
        }
    }
}
