using AutoMapper;
using LoanManagement.Application.DTOs;
using LoanManagement.Domain.Entities;

namespace LoanManagement.Application.Mappings;

public class PrestamoMapeoPerfil : Profile
{
    public PrestamoMapeoPerfil()
    {
        CreateMap<Prestamo, PrestamoDto>()
            .ForMember(dest => dest.EmailUsuario, opt => opt.MapFrom(src => src.Usuario.Email));
    }
}