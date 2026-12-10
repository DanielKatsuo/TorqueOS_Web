using System.ComponentModel.DataAnnotations;

namespace TorqueOS_Domain.Entities
{
    public class UsuarioPermissao : ITenantEntity
    {
        [Key]
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public Usuarios? Usuario { get; set; }
        public int EmpresaId { get; set; }
        public Empresa? Empresa { get; set; }
        public ModuloSistema Modulo { get; set; }
        public bool PodeAcessar { get; set; } = true;
    }
}
