using System.Collections.Generic;
using TorqueOS_Domain.Entities;

namespace TorqueOS_Domain.DTOs.Seguranca
{
    public class UsuarioAutenticadoDTO
    {
        public int IdUsuario { get; set; }
        public int EmpresaId { get; set; }
        public string NomeEmpresa { get; set; } = string.Empty;
        public string Nome { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Perfil { get; set; } = "Operador";
        public bool IsDono { get; set; }
        public bool LembrarMe { get; set; }
        public string SecurityStamp { get; set; } = string.Empty;
        public List<ModuloSistema> ModulosPermitidos { get; set; } = new();
    }
}
