using AutoMapper;
using TorqueOS.Models.Clientes;
using TorqueOS_Domain.DTOs.Clientes;

namespace TorqueOS.Mappings
{
    public class ClienteMappingProfile  : Profile
    {
        public ClienteMappingProfile () {
            CreateMap<CadastrarClientes, CadastrarClientesDTO>();
            CreateMap<VisualizarClientes, VisualizarClientesDTO>().ReverseMap();
        }
    }
}
