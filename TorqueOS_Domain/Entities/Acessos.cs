using System.ComponentModel.DataAnnotations;

namespace TorqueOS_Domain.Entities
{
    public class Acessos
    {
        [Key]
        public int ID_Acesso { get; set; }
        public Usuarios? ID_Usuario { get; set; }
        public DateOnly Dt_Acesso { get; set; }
        public TimeOnly Hr_Acesso { get; set; }
        public string? IP_Address { get; set; }
    }
}
