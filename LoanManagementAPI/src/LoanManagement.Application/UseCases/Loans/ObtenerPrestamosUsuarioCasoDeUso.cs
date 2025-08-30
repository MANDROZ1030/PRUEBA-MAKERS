using AutoMapper;
using LoanManagement.Application.DTOs;
using LoanManagement.Application.Ports;

namespace LoanManagement.Application.UseCases.Loans;

public class ObtenerPrestamosUsuarioCasoDeUso
{
    private readonly IPrestamoRepositorio _prestamoRepositorio;
    private readonly IMapper _mapper;

    public ObtenerPrestamosUsuarioCasoDeUso(IPrestamoRepositorio prestamoRepositorio, IMapper mapper)
    {
        _prestamoRepositorio = prestamoRepositorio;
        _mapper = mapper;
    }

    public async Task<IEnumerable<PrestamoDto>> EjecutarAsync(int usuarioId)
    {
        var prestamos = await _prestamoRepositorio.ObtenerPorUsuarioIdAsync(usuarioId);
        return _mapper.Map<IEnumerable<PrestamoDto>>(prestamos);
    }
}