using Microsoft.Extensions.Primitives;
using System.ComponentModel.DataAnnotations;

namespace TorqueOS.Models.Clientes
{
    public class CadastrarEditarClientes
    {
        public int? Id { get; set; }

        [Required(ErrorMessage = "O nome é obrigatório.")]
        public string? NomeCliente { get; set; }

        [Required(ErrorMessage = "Informe o telefone.")]
        [RegularExpression(@"^\(\d{2}\) \d{4,5}-\d{4}$", ErrorMessage = "Formato de telefone inválido.")]
        public string? Telefone { get; set; }
    }
}
