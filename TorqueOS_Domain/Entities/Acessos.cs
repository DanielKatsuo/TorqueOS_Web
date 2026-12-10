using System;
using System.ComponentModel.DataAnnotations;

namespace TorqueOS_Domain.Entities
{
    public class Acessos : ITenantEntity
    {
        [Key]
        public int ID_Acesso { get; set; }
        public int EmpresaId { get; set; }
        public Empresa? Empresa { get; set; }
        public Usuarios? ID_Usuario { get; set; }
        public string? EmailTentativa { get; set; }
        public DateTime DataHoraAcesso { get; set; } = DateTime.UtcNow;
        public string? IP_Address { get; set; }
        public string? UserAgent { get; set; }
        public bool Sucesso { get; set; }
        public string? MotivoFalha { get; set; }
    }
}

