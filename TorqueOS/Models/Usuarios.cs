using System;

namespace TorqueOS.Models
{
    public class Usuarios
    {
        public int ID_Usuario { get; set; }
        public string? Nome { get; set; }
        public string? Email { get; set; }
        public string? SenhaHash { get; set; }
        public bool Ativo { get; set; } = true;
        public DateTime? Ultimo_Login { get; set; }
        public DateTime DataCadastro { get; set; } = DateTime.UtcNow;
        public string Perfil { get; set; } = "Operador";
    }
}
