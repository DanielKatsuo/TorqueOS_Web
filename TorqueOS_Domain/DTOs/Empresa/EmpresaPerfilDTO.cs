using System;
using System.ComponentModel.DataAnnotations;

namespace TorqueOS_Domain.DTOs.Empresa
{
    public class EmpresaPerfilDTO
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome fantasia é obrigatório.")]
        [StringLength(150, MinimumLength = 2, ErrorMessage = "O nome fantasia deve ter entre 2 e 150 caracteres.")]
        public string NomeFantasia { get; set; } = string.Empty;

        [StringLength(200, ErrorMessage = "A razão social deve ter no máximo 200 caracteres.")]
        public string? RazaoSocial { get; set; }

        [StringLength(20, ErrorMessage = "O CNPJ/CPF deve ter no máximo 20 caracteres.")]
        public string? CNPJ { get; set; }

        [StringLength(30, ErrorMessage = "O telefone deve ter no máximo 30 caracteres.")]
        public string? Telefone { get; set; }

        [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
        [StringLength(150)]
        public string? Email { get; set; }

        [StringLength(250)]
        public string? Endereco { get; set; }

        [StringLength(100)]
        public string? Cidade { get; set; }

        [StringLength(2)]
        public string? Estado { get; set; }

        [StringLength(12)]
        public string? CEP { get; set; }

        public string? LogoUrl { get; set; }

        [StringLength(2000, ErrorMessage = "O termo de garantia deve ter no máximo 2000 caracteres.")]
        public string? TermoGarantiaPadrao { get; set; }

        public bool Ativo { get; set; } = true;
        public DateTime DataCriacao { get; set; }
    }
}
