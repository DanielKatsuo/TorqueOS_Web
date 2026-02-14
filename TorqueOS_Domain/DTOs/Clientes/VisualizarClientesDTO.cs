using System;
using System.Collections.Generic;
using System.Text;

namespace TorqueOS_Domain.DTOs.Clientes
{
    public class VisualizarClientesDTO
    {
        public int IdCliente { get; set; }
        public string? NomeCliente { get; set; }
        public string? Telefone { get; set; }
        public int? TotalRegistros { get; set; }
    }
}
