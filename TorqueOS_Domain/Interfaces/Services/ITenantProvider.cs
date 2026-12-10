namespace TorqueOS_Domain.Interfaces.Services
{
    public interface ITenantProvider
    {
        int? EmpresaId { get; }
        int ObterEmpresaIdObrigatorio();
    }
}
