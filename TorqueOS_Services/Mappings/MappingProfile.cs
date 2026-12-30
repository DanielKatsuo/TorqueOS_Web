using AutoMapper;
using TorqueOS_Domain.DTOs;
using TorqueOS_Domain.DTOs.Clientes;
using TorqueOS_Domain.Entities;

namespace TorqueOS_Services.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        #region Request
        CreateMap<CadastrarClientesDTO, Clientes>()
            .ForMember(dest => dest.Nome, opt => opt.MapFrom(src => src.NomeCliente))
            .ForMember(dest => dest.Contato, opt => opt.MapFrom(src => src.Telefone))
            .ForMember(dest => dest.ID_Cliente, opt => opt.MapFrom(src => src.id));
        #endregion

        #region Response
        CreateMap<Clientes, VisualizarClientesDTO>()
            .ForMember(dest => dest.IdCliente, opt => opt.MapFrom(src => src.ID_Cliente))
            .ForMember(dest => dest.NomeCliente, opt => opt.MapFrom(src => src.Nome))
            .ForMember(dest => dest.Telefone, opt => opt.MapFrom(src => src.Contato));
        #endregion
    }
}
