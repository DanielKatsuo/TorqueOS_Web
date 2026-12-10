using System;
using System.ComponentModel.DataAnnotations;

namespace TorqueOS_Domain.Entities
{
    public class Empresa
    {
        [Key]
        public int Id { get; set; }
        public string NomeFantasia { get; set; } = string.Empty;
        public string? RazaoSocial { get; set; }
        public string? CNPJ { get; set; }
        public string? Telefone { get; set; }
        public string? Email { get; set; }
        public string? Endereco { get; set; }
        public string? Cidade { get; set; }
        public string? Estado { get; set; }
        public string? CEP { get; set; }
        public string? LogoUrl { get; set; }
        public string? TermoGarantiaPadrao { get; set; }
        public bool Ativo { get; set; } = true;
        public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
    }
}
