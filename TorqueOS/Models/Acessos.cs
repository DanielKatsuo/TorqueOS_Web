using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TorqueOS.Models
{
    public class Acessos
    {
        public int ID_Acesso { get; set; }
        public Usuarios? ID_Usuario { get; set; }
        public DateOnly Dt_Acesso { get; set; }
        public TimeOnly Hr_Acesso { get; set; }
        public string? IP_Address { get; set; }
    }
}
