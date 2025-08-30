using AutoMapper;
using LoanManagement.Application.DTOs;
using LoanManagement.Application.Ports;

namespace LoanManagement.Application.UseCases.Loans;

public class ActualizarEstadoPrestamoCasoDeUso
{
    private readonly IPrestamoRepositorio _prestamoRepositorio;
    private readonly IMapper _mapper;

    public ActualizarEstadoPrestamoCasoDeUso(IPrestamoRepositorio prestamoRepositorio, IMapper mapper)
    {
        _prestamoRepositorio = prestamoRepositorio;
        _mapper = mapper;
    }

    public async Task<PrestamoDto> EjecutarAsync(int prestamoId, DTOs.ActualizarEstadoPrestamoRequest request)
    {
        var prestamo = await _prestamoRepositorio.ObtenerPorIdAsync(prestamoId);
        if (prestamo == null)
            throw new ArgumentException("Préstamo no encontrado");

        if (request.Estado == "Aprobado")
            prestamo.Aprobar();
        else if (request.Estado == "Rechazado")
            prestamo.Rechazar(request.MotivoRechazo ?? "Sin motivo especificado");

        var prestamoActualizado = await _prestamoRepositorio.ActualizarAsync(prestamo);
        return _mapper.Map<PrestamoDto>(prestamoActualizado);
    }
}