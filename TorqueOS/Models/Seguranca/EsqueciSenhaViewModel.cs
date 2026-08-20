using System.ComponentModel.DataAnnotations;

namespace TorqueOS.Models.Seguranca
{
    public class EsqueciSenhaViewModel
    {
        [Required(ErrorMessage = "O e-mail é obrigatório.")]
        [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
        public string Email { get; set; } = string.Empty;
    }
}
