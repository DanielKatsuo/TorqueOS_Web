using System.ComponentModel.DataAnnotations;

namespace TorqueOS_Domain.Entities
{
    public class Usuarios
    {
        [Key]
        public int ID_Usuario { get; set; }
        public string? Nome { get; set; }
        public string? Email { get; set; }
        public string? Senha { get; set; }
        public bool? Ativo { get; set; }
        public DateOnly Ultimo_Login { get; set; }
    }
}
