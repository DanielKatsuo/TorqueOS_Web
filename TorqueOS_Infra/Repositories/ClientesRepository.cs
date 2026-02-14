using System;
using System.Collections.Generic;
using System.Text;
using TorqueOS_Domain.Entities;
using TorqueOS_Domain.Interfaces.Infra;
using TorqueOS_Infra.Data;

namespace TorqueOS_Infra.Repositories
{
    public class ClientesRepository(DataContext context) : BaseRepository<Clientes>(context), IClientesRepository
    {
    }
}
