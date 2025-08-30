using System;

namespace LoanManagement.Domain.Entities
{
    public class Prestamo
    {
        public int Id { get; private set; } 
        public int UsuarioId { get; private set; } 
        public decimal Monto { get; private set; }
        public int Plazo { get; private set; }
        public string Estado { get; private set; } = "Pendiente";
        public DateTime FechaSolicitud { get; private set; } = DateTime.UtcNow;

        public virtual Usuario Usuario { get; private set; } = null!;

        public Prestamo() { }

        public Prestamo(int usuarioId, decimal monto, int plazoMeses)
        {
            UsuarioId = usuarioId;
            Monto = monto > 0 ? monto : throw new ArgumentException("El monto debe ser mayor a 0");
            Plazo = plazoMeses > 0 && plazoMeses <= 360
                ? plazoMeses
                : throw new ArgumentException("El plazo debe estar entre 1 y 360 meses");
        }

        public void Aprobar()
        {
            if (Estado != "Pendiente")
                throw new InvalidOperationException("Solo se pueden aprobar préstamos pendientes");

            Estado = "Aprobado";
        }

        public void Rechazar(string motivo)
        {
            if (Estado != "Pendiente")
                throw new InvalidOperationException("Solo se pueden rechazar préstamos pendientes");

            Estado = "Rechazado";
        }
    }
}