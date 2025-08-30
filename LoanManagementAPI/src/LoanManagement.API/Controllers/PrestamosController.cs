using LoanManagement.Application.DTOs;
using LoanManagement.Application.UseCases.Loans;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LoanManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PrestamosController : ControllerBase
{
    private readonly CrearPrestamoCasoDeUso _crearPrestamoCasoDeUso;
    private readonly ObtenerPrestamosUsuarioCasoDeUso _obtenerPrestamosUsuarioCasoDeUso;
    private readonly ActualizarEstadoPrestamoCasoDeUso _actualizarEstadoPrestamoCasoDeUso;

    public PrestamosController(
        CrearPrestamoCasoDeUso crearPrestamoCasoDeUso,
        ObtenerPrestamosUsuarioCasoDeUso obtenerPrestamosUsuarioCasoDeUso,
        ActualizarEstadoPrestamoCasoDeUso actualizarEstadoPrestamoCasoDeUso)
    {
        _crearPrestamoCasoDeUso = crearPrestamoCasoDeUso;
        _obtenerPrestamosUsuarioCasoDeUso = obtenerPrestamosUsuarioCasoDeUso;
        _actualizarEstadoPrestamoCasoDeUso = actualizarEstadoPrestamoCasoDeUso;
    }

    [HttpPost]
    public async Task<ActionResult<PrestamoDto>> CrearPrestamo([FromBody] Application.DTOs.CrearPrestamoRequest request)
    {
        try
        {
            var usuarioId = ObtenerUsuarioIdActual();
            var resultado = await _crearPrestamoCasoDeUso.EjecutarAsync(usuarioId, request);
            return CreatedAtAction(nameof(ObtenerMisPrestamos), resultado);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    [HttpGet("mis-prestamos")]
    public async Task<ActionResult<IEnumerable<PrestamoDto>>> ObtenerMisPrestamos()
    {
        try
        {
            var usuarioId = ObtenerUsuarioIdActual();
            var resultado = await _obtenerPrestamosUsuarioCasoDeUso.EjecutarAsync(usuarioId);
            return Ok(resultado);
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized(new { mensaje = "Usuario no autenticado" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    [HttpPut("{id}/estado")]
    [Authorize(Roles = "Administrador")]
    public async Task<ActionResult<PrestamoDto>> ActualizarEstadoPrestamo(int id, [FromBody] Application.DTOs.ActualizarEstadoPrestamoRequest request)
    {
        try
        {
            var resultado = await _actualizarEstadoPrestamoCasoDeUso.EjecutarAsync(id, request);
            return Ok(resultado);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    private int ObtenerUsuarioIdActual()
    {
        try
        {
            var usuarioIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(usuarioIdClaim))
            {
                throw new UnauthorizedAccessException("Usuario no autenticado");
            }

            if (!int.TryParse(usuarioIdClaim, out int usuarioId))
            {
                throw new InvalidOperationException("ID de usuario inválido");
            }

            return usuarioId;
        }
        catch (Exception ex)
        {
            throw new UnauthorizedAccessException($"Error al obtener ID de usuario: {ex.Message}");
        }
    }
}