using System.ComponentModel.DataAnnotations;

namespace TorqueOS_Domain.DTOs.Seguranca
{
    public class RecuperarSenhaDTO
    {
        [Required(ErrorMessage = "O e-mail é obrigatório.")]
        [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
        public string Email { get; set; } = string.Empty;
    }
}
