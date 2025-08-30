using LoanManagement.Application.DTOs;
using LoanManagement.Application.Ports;
using LoanManagement.Domain.Entities;

namespace LoanManagement.Application.UseCases.Auth;

public class IniciarSesionCasoDeUso
{
    private readonly IUsuarioRepositorio _usuarioRepositorio;
    private readonly IJwtServicio _jwtServicio;
    private readonly IHasherContrasena _hasherContrasena;

    public IniciarSesionCasoDeUso(
        IUsuarioRepositorio usuarioRepositorio,
        IJwtServicio jwtServicio,
        IHasherContrasena hasherContrasena)
    {
        _usuarioRepositorio = usuarioRepositorio;
        _jwtServicio = jwtServicio;
        _hasherContrasena = hasherContrasena;
    }

    public async Task<IniciarSesionResponse> EjecutarAsync(IniciarSesionRequest request)
    {
        var usuario = await _usuarioRepositorio.ObtenerPorEmailAsync(request.Email);

        if (usuario == null)
        {
            throw new UnauthorizedAccessException("Credenciales inválidas");
        }
        Console.WriteLine($"Email: {request.Email}");
        Console.WriteLine($"Contraseña ingresada: {request.Contrasena}");
        Console.WriteLine($"Hash almacenado: {usuario.HashContrasena}");
        if (!_hasherContrasena.Verificar(request.Contrasena, usuario.HashContrasena))
        {
            throw new UnauthorizedAccessException("Credenciales inválidas");
        }

        var token = _jwtServicio.GenerarToken(usuario);

        return new IniciarSesionResponse
        {
            Token = token,
            Email = usuario.Email,
            Rol = usuario.Rol
        };
    }
}