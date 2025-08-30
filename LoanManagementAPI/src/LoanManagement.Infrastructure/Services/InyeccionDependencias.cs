using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using LoanManagement.Application.Ports;
using LoanManagement.Infrastructure.Data;
using LoanManagement.Infrastructure.Repositories;
using LoanManagement.Infrastructure.Services;

namespace LoanManagement.Infrastructure.Services;

public static class InyeccionDependencias
{
    public static IServiceCollection AgregarInfraestructura(this IServiceCollection servicios, IConfiguration configuracion)
    {
        servicios.AddDbContext<ContextoPrestamos>(options =>
            options.UseSqlServer(configuracion.GetConnectionString("ConexionPorDefecto")));

        servicios.AddScoped<IPrestamoRepositorio, PrestamoRepositorio>();
        servicios.AddScoped<IUsuarioRepositorio, UsuarioRepositorio>();
        servicios.AddScoped<IJwtServicio, JwtServicio>();
        servicios.AddScoped<IHasherContrasena, HasherContrasena>();

        return servicios;
    }
}