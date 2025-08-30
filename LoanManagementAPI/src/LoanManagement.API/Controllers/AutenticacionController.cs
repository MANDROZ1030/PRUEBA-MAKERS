using Microsoft.AspNetCore.Mvc;
using LoanManagement.Application.DTOs;
using LoanManagement.Application.UseCases.Auth;

namespace LoanManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AutenticacionController : ControllerBase
{
    private readonly IniciarSesionCasoDeUso _iniciarSesionCasoDeUso;

    public AutenticacionController(IniciarSesionCasoDeUso iniciarSesionCasoDeUso)
    {
        _iniciarSesionCasoDeUso = iniciarSesionCasoDeUso;
    }

    [HttpPost("iniciar-sesion")]
    public async Task<ActionResult<IniciarSesionResponse>> IniciarSesion([FromBody] IniciarSesionRequest request)
    {
        var resultado = await _iniciarSesionCasoDeUso.EjecutarAsync(request);

        if (resultado == null)
            return Unauthorized(new { mensaje = "Credenciales inválidas" });

        return Ok(resultado);
    }
}