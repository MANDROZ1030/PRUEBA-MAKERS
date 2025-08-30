using Microsoft.EntityFrameworkCore;
using LoanManagement.Domain.Entities;
using LoanManagement.Application.Ports;
using LoanManagement.Infrastructure.Data;

namespace LoanManagement.Infrastructure.Repositories;

public class PrestamoRepositorio : IPrestamoRepositorio
{
    private readonly ContextoPrestamos _contexto;

    public PrestamoRepositorio(ContextoPrestamos contexto)
    {
        _contexto = contexto;
    }

    public async Task<Prestamo?> ObtenerPorIdAsync(int id)
    {
        return await _contexto.Prestamos
            .Include(p => p.Usuario)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<IEnumerable<Prestamo>> ObtenerPorUsuarioIdAsync(int usuarioId)
    {
        return await _contexto.Prestamos
            .Include(p => p.Usuario)
            .Where(p => p.UsuarioId == usuarioId)
            .OrderByDescending(p => p.FechaSolicitud)
            .ToListAsync();
    }

    public async Task<IEnumerable<Prestamo>> ObtenerTodosAsync()
    {
        return await _contexto.Prestamos
            .Include(p => p.Usuario)
            .OrderByDescending(p => p.FechaSolicitud)
            .ToListAsync();
    }

    public async Task<Prestamo> AgregarAsync(Prestamo prestamo)
    {
        _contexto.Prestamos.Add(prestamo);
        await _contexto.SaveChangesAsync();
        return prestamo;
    }

    public async Task<Prestamo> ActualizarAsync(Prestamo prestamo)
    {
        _contexto.Prestamos.Update(prestamo);
        await _contexto.SaveChangesAsync();
        return prestamo;
    }
}