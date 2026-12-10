using System.ComponentModel.DataAnnotations;

namespace TorqueOS_Domain.DTOs.Seguranca
{
    public class CadastrarUsuarioDTO
    {
        // Dados da Empresa (Oficina)
        [Required(ErrorMessage = "O nome fantasia da oficina é obrigatório.")]
        [StringLength(150, MinimumLength = 2, ErrorMessage = "O nome fantasia deve ter entre 2 e 150 caracteres.")]
        public string NomeFantasia { get; set; } = string.Empty;

        [StringLength(20, ErrorMessage = "CNPJ/CPF deve ter no máximo 20 caracteres.")]
        public string? CNPJ { get; set; }

        [StringLength(30, ErrorMessage = "Telefone deve ter no máximo 30 caracteres.")]
        public string? TelefoneEmpresa { get; set; }

        [StringLength(250, ErrorMessage = "Endereço deve ter no máximo 250 caracteres.")]
        public string? EnderecoEmpresa { get; set; }

        [StringLength(100)]
        public string? CidadeEmpresa { get; set; }

        [StringLength(2)]
        public string? EstadoEmpresa { get; set; }

        // Dados do Usuário Administrador (Dono)
        [Required(ErrorMessage = "O nome é obrigatório.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "O nome deve ter entre 3 e 100 caracteres.")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "O e-mail é obrigatório.")]
        [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "A senha é obrigatória.")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "A senha deve ter no mínimo 8 caracteres.")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&#^()_+=\-{}\[\]:;<>,.?/\\|]).{8,}$",
            ErrorMessage = "A senha deve conter ao menos uma letra maiúscula, uma minúscula, um número e um caractere especial.")]
        [DataType(DataType.Password)]
        public string Senha { get; set; } = string.Empty;

        [Required(ErrorMessage = "A confirmação de senha é obrigatória.")]
        [Compare("Senha", ErrorMessage = "As senhas não conferem.")]
        [DataType(DataType.Password)]
        public string ConfirmarSenha { get; set; } = string.Empty;
    }
}
