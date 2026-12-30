using System;
using System.ComponentModel.DataAnnotations;

namespace TorqueOS_Domain.Entities
{
    public class CategoriaPeca : ITenantEntity
    {
        [Key]
        public int ID_Categoria { get; set; }
        public int EmpresaId { get; set; }
        public Empresa? Empresa { get; set; }
        public string Nome { get; set; } = string.Empty;
        public bool Ativo { get; set; } = true;
        public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
    }
}
