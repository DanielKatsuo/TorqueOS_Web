using System;
using System.Collections.Generic;
using System.Text;
using TorqueOS_Domain.DTOs.Clientes;
using TorqueOS_Domain.Entities;

namespace TorqueOS_Domain.Interfaces.Services
{
    public interface IClientesService
    {
        Task AdicionarClientes(CadastrarClientesDTO request);
        Task<IEnumerable<VisualizarClientesDTO>> ObterClientesParaGrid(int pagina, int tamanhoPagina);
        Task<int> GetTotalClientes();
        Task<VisualizarClientesDTO> ObterClienteUnico(int id);
        Task<bool> AtualizarCliente (CadastrarClientesDTO request);

    }
}
