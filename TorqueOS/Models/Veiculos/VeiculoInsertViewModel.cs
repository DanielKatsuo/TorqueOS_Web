using System.ComponentModel.DataAnnotations;

namespace TorqueOS.Models
{
    public class VeiculoInsertViewModel
    {
        public int? ID_Veiculo { get; set; }

        [Required(ErrorMessage = "O Cliente é obrigatório.")]
        public int? ID_Cliente { get; set; }

        [Required(ErrorMessage = "A Placa é obrigatória.")]
        [StringLength(8, ErrorMessage = "A Placa deve ter no máximo 8 caracteres.")]
        public string? Placa { get; set; }

        public string? Marca { get; set; }
        
        public string? Modelo { get; set; }
        
        [StringLength(4, ErrorMessage = "O Ano deve ter 4 dígitos.")]
        public string? Ano { get; set; }
    }
}
