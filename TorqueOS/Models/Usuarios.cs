namespace TorqueOS.Models
{
    public class Usuarios
    {
        public int ID_Usuario { get; set; }
        public string? Nome { get; set; }
        public string? Email { get; set; }
        public string? Senha { get; set; }
        public bool? Ativo { get; set; }
        public DateOnly Ultimo_Login { get; set; }
    }
}
