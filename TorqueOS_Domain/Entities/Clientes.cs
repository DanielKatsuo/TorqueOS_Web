using System.ComponentModel.DataAnnotations;

namespace TorqueOS_Domain.Entities
{
    public class Clientes
    {
        public required int ID_Cliente { get; set; }
        public required string Nome { get; set; }
        public required string Contato { get; set; }
        public DateTime DT_Cadastro { get; set; }
        public string? Usuario { get; set; }
    }
}
