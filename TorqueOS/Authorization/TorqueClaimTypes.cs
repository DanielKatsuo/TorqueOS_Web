using System.Security.Claims;
using TorqueOS_Domain.Entities;

namespace TorqueOS.Authorization
{
    public static class TorqueClaimTypes
    {
        public const string EmpresaId = "EmpresaId";
        public const string NomeEmpresa = "NomeEmpresa";
        public const string IsDono = "IsDono";
        public const string Modulo = "Modulo";
        public const string SecurityStamp = "SecurityStamp";
    }

    public static class ClaimsPrincipalExtensions
    {
        public static bool EhDono(this ClaimsPrincipal? user)
        {
            if (user?.Identity?.IsAuthenticated != true) return false;
            return string.Equals(user.FindFirstValue(TorqueClaimTypes.IsDono), "true", System.StringComparison.OrdinalIgnoreCase);
        }

        public static bool TemAcessoModulo(this ClaimsPrincipal? user, ModuloSistema modulo)
        {
            if (user?.Identity?.IsAuthenticated != true) return false;
            if (user.EhDono()) return true;
            return user.HasClaim(TorqueClaimTypes.Modulo, modulo.ToString());
        }

        public static int? ObterEmpresaId(this ClaimsPrincipal? user)
        {
            var val = user?.FindFirstValue(TorqueClaimTypes.EmpresaId);
            return int.TryParse(val, out var id) && id > 0 ? id : null;
        }

        public static int? ObterUsuarioId(this ClaimsPrincipal? user)
        {
            var val = user?.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(val, out var id) && id > 0 ? id : null;
        }

        public static string ObterNomeEmpresa(this ClaimsPrincipal? user)
        {
            return user?.FindFirstValue(TorqueClaimTypes.NomeEmpresa) ?? "TorqueOS";
        }
    }
}
