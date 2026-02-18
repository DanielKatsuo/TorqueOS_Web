using System;
using System.Collections.Generic;
using System.Text;
using TorqueOS_Domain.Entities;

namespace TorqueOS_Domain.Interfaces.Infra
{
    public interface IClientesRepository : IBaseRepository<Clientes>
    {
        Task<IEnumerable<Clientes>> GetClientesForGrid(int pagina, int tamanhoPagina, string? termoPesquisa);
        Task<int> GetTotalClientes(string? termoPesquisa);
        Task<bool> UpdateCliente(Clientes dados);
    }
}
