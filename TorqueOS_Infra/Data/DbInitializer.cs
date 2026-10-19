using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TorqueOS_Domain.Entities;
using TorqueOS_Domain.Interfaces.Services;

namespace TorqueOS_Infra.Data
{
    public static class DbInitializer
    {
        public static async Task SeedAdminAsync(DataContext context, IPasswordHasherService passwordHasher)
        {
            try
            {
                await context.Database.EnsureCreatedAsync();

                try
                {
                    await context.Database.ExecuteSqlRawAsync(@"
                        ALTER TABLE ""Servico"" ADD COLUMN IF NOT EXISTS ""Quilometragem"" integer NULL;
                        ALTER TABLE ""Servico"" ADD COLUMN IF NOT EXISTS ""DefeitoReclamado"" text NULL;
                        ALTER TABLE ""Servico"" ADD COLUMN IF NOT EXISTS ""Diagnostico"" text NULL;
                        ALTER TABLE ""Servico"" ADD COLUMN IF NOT EXISTS ""Desconto"" numeric(18,2) DEFAULT 0 NULL;
                        ALTER TABLE ""Veiculo"" ADD COLUMN IF NOT EXISTS ""Quilometragem"" integer NULL;
                    ");
                }
                catch (Exception sqlEx)
                {
                    Console.WriteLine($"Aviso schema migration: {sqlEx.Message}");
                }

                if (!await context.Usuario.AnyAsync())
                {
                    var admin = new Usuarios
                    {
                        Nome = "Administrador",
                        Email = "admin@torqueos.com",
                        SenhaHash = passwordHasher.HashPassword("Admin@123456"),
                        Perfil = "Admin",
                        Ativo = true,
                        DataCadastro = DateTime.UtcNow
                    };

                    await context.Usuario.AddAsync(admin);
                    await context.SaveChangesAsync();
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
                Console.WriteLine($"Erro ao inicializar banco de dados: {ex.Message}");
            }
        }
    }
}
