using Microsoft.EntityFrameworkCore;
using LoanManagement.Domain.Entities;
using LoanManagement.Application.Ports;
using LoanManagement.Infrastructure.Data;

namespace LoanManagement.Infrastructure.Repositories;

public class UsuarioRepositorio : IUsuarioRepositorio
{
    private readonly ContextoPrestamos _contexto;

    public UsuarioRepositorio(ContextoPrestamos contexto)
    {
        _contexto = contexto;
    }

    public async Task<Usuario?> ObtenerPorEmailAsync(string email)
    {
        return await _contexto.Usuarios
            .Include(u => u.Prestamos)
            .FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task<Usuario?> ObtenerPorIdAsync(int id)
    {
        return await _contexto.Usuarios
            .Include(u => u.Prestamos)
            .FirstOrDefaultAsync(u => u.Id == id);
    }
}