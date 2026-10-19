using System;
using System.Collections.Generic;
using System.Text;
using TorqueOS_Domain.DTOs.Clientes;
using TorqueOS_Domain.Entities;

namespace TorqueOS_Domain.Interfaces.Services
{
    public interface IClientesService
    {
        Task<int> AdicionarClientes(CadastrarClientesDTO request);
        Task<IEnumerable<VisualizarClientesDTO>> ObterClientesParaGrid(int pagina, int tamanhoPagina, string? termoPesquisa);
        Task<int> GetTotalClientes(string? termoPesquisa);
        Task<VisualizarClientesDTO> ObterClienteUnico(int id);
        Task<bool> AtualizarCliente(CadastrarClientesDTO request);
        Task<(int veiculosCount, int servicosCount)> ObterContagemParaExclusao(int id);
        Task ExcluirCliente(int id);

    }
}
