using Microsoft.AspNetCore.Http;
using System;
using System.Security.Claims;
using TorqueOS_Domain.Interfaces.Services;

namespace TorqueOS.Authorization
{
    public class HttpTenantProvider(IHttpContextAccessor httpContextAccessor) : ITenantProvider
    {
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        public int? EmpresaId
        {
            get
            {
                var claim = _httpContextAccessor.HttpContext?.User?.FindFirstValue(TorqueClaimTypes.EmpresaId);
                return int.TryParse(claim, out var id) && id > 0 ? id : null;
            }
        }

        public int ObterEmpresaIdObrigatorio()
        {
            return EmpresaId ?? throw new UnauthorizedAccessException("Contexto de empresa (tenant) não identificado para a requisição atual.");
        }
    }
}
