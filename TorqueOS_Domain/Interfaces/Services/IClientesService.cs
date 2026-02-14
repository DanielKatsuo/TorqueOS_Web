using System;
using System.Collections.Generic;
using System.Text;
using TorqueOS_Domain.DTOs.Clientes;

namespace TorqueOS_Domain.Interfaces.Services
{
    public interface IClientesService
    {
        Task AdicionarClientes(CadastrarClientesDTO request);
    }
}
