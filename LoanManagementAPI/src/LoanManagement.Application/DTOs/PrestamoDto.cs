
namespace LoanManagement.Application.DTOs;
public class PrestamoDto
{
    public int Id { get; set; }
    public decimal Monto { get; set; }
    public int PlazoMeses { get; set; }
    public string Estado { get; set; } = string.Empty;
    public DateTime FechaSolicitud { get; set; }
    public string EmailUsuario { get; set; } = string.Empty;
}

public class CrearPrestamoRequest
{
    public decimal Monto { get; set; }
    public int PlazoMeses { get; set; }
}

public class ActualizarEstadoPrestamoRequest
{
    public string Estado { get; set; } = string.Empty;
    public string? MotivoRechazo { get; set; }
}

public class IniciarSesionRequest
{
    public string Email { get; set; } = string.Empty;
    public string Contrasena { get; set; } = string.Empty;
}

public class IniciarSesionResponse
{
    public string Token { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Rol { get; set; } = string.Empty;
}