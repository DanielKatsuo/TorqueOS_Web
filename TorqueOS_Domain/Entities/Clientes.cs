using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TorqueOS_Domain.Entities
{
    public class Clientes
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public required int ID_Cliente { get; set; }
        [Key]
        public required string Nome { get; set; }
        [Key]
        public required string Contato { get; set; }
        public DateTime DT_Cadastro { get; set; }
        public string? Usuario { get; set; }
    }
}
