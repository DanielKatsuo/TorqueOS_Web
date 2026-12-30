using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;
using TorqueOS_Domain.Interfaces.Services;
using TorqueOS_Services.Services;
using TorqueOS_Services.Mappings;
using AutoMapper;

namespace TorqueOS_Services.Extensions
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddAutoMapper(cfg => { }, typeof(MappingProfile));
            services.AddTransient<IClientesService, ClientesService>();
            services.AddTransient<IFinanceiroService, FinanceiroService>();
            services.AddTransient<IPecasService, PecasService>();
            services.AddSingleton<IPasswordHasherService, PasswordHasherService>();
            services.AddScoped<ISegurancaService, SegurancaService>();
            services.AddScoped<IEmpresaService, EmpresaService>();
            services.AddScoped<IGestaoUsuariosService, GestaoUsuariosService>();

            return services;
        }
    }
}