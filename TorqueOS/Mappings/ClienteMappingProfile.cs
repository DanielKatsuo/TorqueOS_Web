using AutoMapper;
using TorqueOS.Models.Clientes;
using TorqueOS_Domain.DTOs.Clientes;

namespace TorqueOS.Mappings
{
    public class ClienteMappingProfile  : Profile
    {
        public ClienteMappingProfile () {
            CreateMap<CadastrarEditarClientes, CadastrarClientesDTO>();

            CreateMap<CadastrarEditarClientes, EditarClientesDTO>();
            CreateMap<VisualizarClientes, VisualizarClientesDTO>().ReverseMap();
            CreateMap<VisualizarClientesDTO, CadastrarEditarClientes>();
        }
    }
}
