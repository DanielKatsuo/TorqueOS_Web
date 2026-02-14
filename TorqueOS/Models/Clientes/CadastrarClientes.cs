using Microsoft.Extensions.Primitives;
using System.ComponentModel.DataAnnotations;

namespace TorqueOS.Models.Clientes
{
    public class CadastrarClientes
    {
        public string? NomeCliente { get; set; }
        public string? Telefone { get; set; }
    }
}
