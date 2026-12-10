using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TorqueOS_Domain.Entities
{
    public class Clientes : ITenantEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public required int ID_Cliente { get; set; }
        public int EmpresaId { get; set; }
        public Empresa? Empresa { get; set; }
        [Key]
        public required string Nome { get; set; }
        [Key]
        public required string Contato { get; set; }
        public DateTime DT_Cadastro { get; set; }
        public string? Usuario { get; set; }
    }
}
