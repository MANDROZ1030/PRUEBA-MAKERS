using LoanManagement.Domain.Entities;

public interface IPrestamoRepositorio
{
    Task<Prestamo?> ObtenerPorIdAsync(int id);
    Task<IEnumerable<Prestamo>> ObtenerPorUsuarioIdAsync(int usuarioId);
    Task<IEnumerable<Prestamo>> ObtenerTodosAsync();
    Task<Prestamo> AgregarAsync(Prestamo prestamo);
    Task<Prestamo> ActualizarAsync(Prestamo prestamo);
}