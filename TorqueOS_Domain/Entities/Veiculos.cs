using System.ComponentModel.DataAnnotations;

namespace TorqueOS_Domain.Entities
{
    public class Veiculos : ITenantEntity
    {
        [Key]
        public int ID_Veiculo { get; set; }
        public int EmpresaId { get; set; }
        public Empresa? Empresa { get; set; }
        public Clientes? ID_Cliente { get; set; }
        public string? Placa { get; set; }
        public string? Marca { get; set; }
        public string? Modelo { get; set; }
        public string? Ano { get; set; }
        public string? Usuario { get; set; }
        public int? Quilometragem { get; set; }
    }
}
