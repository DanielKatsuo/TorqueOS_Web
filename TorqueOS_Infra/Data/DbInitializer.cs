using System;
using System.Collections.Generic;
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
        public static async Task SeedAdminAsync(
            DataContext context,
            IPasswordHasherService passwordHasher,
            IConfiguration configuration,
            ILogger? logger = null)
        {
            try
            {
                if (!await context.Usuario.AnyAsync())
                {
                    var adminEmail = configuration["SeedAdmin:Email"] ?? Environment.GetEnvironmentVariable("SEED_ADMIN_EMAIL");
                    var adminPassword = configuration["SeedAdmin:Password"] ?? Environment.GetEnvironmentVariable("SEED_ADMIN_PASSWORD");

                    if (string.IsNullOrWhiteSpace(adminEmail) || string.IsNullOrWhiteSpace(adminPassword))
                    {
                        logger?.LogWarning("Nenhum usuário encontrado e variáveis SeedAdmin:Email / SeedAdmin:Password não configuradas. Seed de administrador ignorado por segurança.");
                    }
                    else
                    {
                        var admin = new Usuarios
                        {
                            Nome = "Administrador",
                            Email = adminEmail.Trim().ToLower(),
                            SenhaHash = passwordHasher.HashPassword(adminPassword),
                            Perfil = "Admin",
                            Ativo = true,
                            DataCadastro = DateTime.UtcNow,
                            SecurityStamp = Guid.NewGuid().ToString("N")
                        };

                        await context.Usuario.AddAsync(admin);
                        await context.SaveChangesAsync();
                        logger?.LogInformation("Usuário administrador inicial provisionado via configuração segura.");
                    }
                }

                if (!await context.Peca.AnyAsync())
                {
                    var pecasIniciais = new List<Pecas>
                    {
                        new Pecas
                        {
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
