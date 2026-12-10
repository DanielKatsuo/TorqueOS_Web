using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TorqueOS_Domain.Entities
{
    public class Usuarios : ITenantEntity
    {
        [Key]
        public int ID_Usuario { get; set; }
        public int EmpresaId { get; set; }
        public Empresa? Empresa { get; set; }
        public string? Nome { get; set; }
        public string? Email { get; set; }
        public string? SenhaHash { get; set; }
        public bool Ativo { get; set; } = true;
        public bool IsDono { get; set; } = false;
        public DateTime? Ultimo_Login { get; set; }
        public DateTime DataCadastro { get; set; } = DateTime.UtcNow;
        public DateTime? DataAtualizacao { get; set; }
        public int TentativasFalhas { get; set; } = 0;
        public DateTime? BloqueioAte { get; set; }
        public string? TokenRecuperacao { get; set; }
        public DateTime? TokenRecuperacaoExpiracao { get; set; }
        public string Perfil { get; set; } = "Operador";
        public string? SecurityStamp { get; set; } = Guid.NewGuid().ToString("N");
        public ICollection<UsuarioPermissao> Permissoes { get; set; } = new List<UsuarioPermissao>();
    }
}

