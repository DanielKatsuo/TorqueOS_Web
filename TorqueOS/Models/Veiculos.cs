using TorqueOS.Models.Clientes;

namespace TorqueOS.Models
{
    public class Veiculos
    {
        public int ID_Veiculo { get; set; }
        public CadastrarEditarClientes? ID_Cliente { get; set; }
        public string? Placa { get; set; }
        public string? Marca { get; set; }
        public string? Modelo { get; set; }
        public string? Ano { get; set; }
        public string? Usuario { get; set; }
    }
}
