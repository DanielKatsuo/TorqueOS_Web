using AutoMapper;
using TorqueOS_Domain.DTOs;
using TorqueOS_Domain.DTOs.Clientes;
using TorqueOS_Domain.Entities;

namespace TorqueOS_Services.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<CadastrarClientesDTO, Clientes>()
            .ForMember(dest => dest.Nome, opt => opt.MapFrom(src => src.NomeCliente))
            .ForMember(dest => dest.Contato, opt => opt.MapFrom(src => src.Telefone));
    }
}
