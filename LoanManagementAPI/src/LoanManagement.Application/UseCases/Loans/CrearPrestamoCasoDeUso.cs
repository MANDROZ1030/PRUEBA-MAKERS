using AutoMapper;
using LoanManagement.Application.DTOs;
using LoanManagement.Application.Ports;
using LoanManagement.Domain.Entities;

namespace LoanManagement.Application.UseCases.Loans;

public class CrearPrestamoCasoDeUso
{
    private readonly IPrestamoRepositorio _prestamoRepositorio;
    private readonly IUsuarioRepositorio _usuarioRepositorio;
    private readonly IMapper _mapper;

    public CrearPrestamoCasoDeUso(IPrestamoRepositorio prestamoRepositorio, IUsuarioRepositorio usuarioRepositorio, IMapper mapper)
    {
        _prestamoRepositorio = prestamoRepositorio;
        _usuarioRepositorio = usuarioRepositorio;
        _mapper = mapper;
    }

    public async Task<PrestamoDto> EjecutarAsync(int usuarioId, DTOs.CrearPrestamoRequest request)
    {
        var usuario = await _usuarioRepositorio.ObtenerPorIdAsync(usuarioId);
        if (usuario == null)
            throw new ArgumentException("Usuario no encontrado");

        var prestamo = new Prestamo(usuarioId, request.Monto, request.PlazoMeses);
        var prestamoCreado = await _prestamoRepositorio.AgregarAsync(prestamo);

        return _mapper.Map<PrestamoDto>(prestamoCreado);
    }
}