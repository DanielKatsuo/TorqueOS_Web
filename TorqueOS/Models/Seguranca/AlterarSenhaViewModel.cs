using System.ComponentModel.DataAnnotations;

namespace TorqueOS.Models.Seguranca
{
    public class AlterarSenhaViewModel
    {
        [Required(ErrorMessage = "A senha atual é obrigatória.")]
        [DataType(DataType.Password)]
        public string SenhaAtual { get; set; } = string.Empty;

        [Required(ErrorMessage = "A nova senha é obrigatória.")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "A nova senha deve ter no mínimo 8 caracteres.")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&#^()_+=\-{}\[\]:;<>,.?/\\|]).{8,}$",
            ErrorMessage = "A nova senha deve conter ao menos uma letra maiúscula, uma minúscula, um número e um caractere especial.")]
        [DataType(DataType.Password)]
        public string NovaSenha { get; set; } = string.Empty;

        [Required(ErrorMessage = "A confirmação da nova senha é obrigatória.")]
        [Compare("NovaSenha", ErrorMessage = "A confirmação não coincide com a nova senha.")]
        [DataType(DataType.Password)]
        public string ConfirmarNovaSenha { get; set; } = string.Empty;
    }
}
