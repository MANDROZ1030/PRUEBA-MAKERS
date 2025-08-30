using System;
using System.Collections.Generic;

namespace LoanManagement.Domain.Entities
{
    public class Usuario
    {
        public int Id { get; private set; }
        public string Nombre { get; private set; } = string.Empty; 
        public string Email { get; private set; } = string.Empty;
        public string HashContrasena { get; private set; } = string.Empty;
        public string Rol { get; private set; } = "Usuario";
        public DateTime FechaCreacion { get; private set; } = DateTime.UtcNow;

        public virtual ICollection<Prestamo> Prestamos { get; private set; } = new List<Prestamo>();

        private Usuario() { }

        public Usuario(string nombre, string email, string hashContrasena, string rol) 
        {
            Nombre = nombre;
            Email = email;
            HashContrasena = hashContrasena;
            Rol = rol;
        }

        public bool EsAdministrador => Rol == "Administrador";
    }
}