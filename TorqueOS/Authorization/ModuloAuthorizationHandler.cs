using Microsoft.AspNetCore.Authorization;
using System.Threading.Tasks;
using TorqueOS_Domain.Entities;

namespace TorqueOS.Authorization
{
    public class ModuloRequirement(ModuloSistema modulo) : IAuthorizationRequirement
    {
        public ModuloSistema Modulo { get; } = modulo;
    }

    public class ModuloAuthorizationHandler : AuthorizationHandler<ModuloRequirement>
    {
        protected override Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            ModuloRequirement requirement)
        {
            if (context.User.TemAcessoModulo(requirement.Modulo))
            {
                context.Succeed(requirement);
            }

            return Task.CompletedTask;
        }
    }
}
