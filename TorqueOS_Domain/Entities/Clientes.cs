using System.ComponentModel.DataAnnotations;

namespace TorqueOS_Domain.Entities
{
    public class Clientes
    {
        [Key]
        public int? ID_Cliente { get; set; }
        public string? Nome { get; set; }
        public string? Contato { get; set; }
        public DateTime DT_Cadastro { get; set; }
        public string? Usuario { get; set; }
    }
}
