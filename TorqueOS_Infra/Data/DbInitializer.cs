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
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao inicializar usuário administrador: {ex.Message}");
            }
        }
    }
}
