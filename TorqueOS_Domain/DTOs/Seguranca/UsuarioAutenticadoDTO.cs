namespace TorqueOS_Domain.DTOs.Seguranca
{
    public class UsuarioAutenticadoDTO
    {
        public int IdUsuario { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Perfil { get; set; } = "Operador";
        public bool LembrarMe { get; set; }
        public string SecurityStamp { get; set; } = string.Empty;
    }
}
