using System.ComponentModel.DataAnnotations;

namespace TorqueOS_Domain.Entities
{
    public class Clientes
    {
        [Key]
        public required int ID_Cliente { get; set; }
        [Key]
        public required string Nome { get; set; }
        [Key]
        public required string Contato { get; set; }
        public DateTime DT_Cadastro { get; set; }
        public string? Usuario { get; set; }
    }
}
