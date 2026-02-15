using System;
using System.Collections.Generic;
using System.Text;

namespace TorqueOS_Domain.DTOs.Clientes
{
    public class EditarClientesDTO
    {
        public int IdCliente { get; set; }
        public string? NomeCliente { get; set; }
        public string? Telefone { get; set; }
    }
}
