using Microsoft.EntityFrameworkCore;
using LoanManagement.Domain.Entities;

namespace LoanManagement.Infrastructure.Data;

public class ContextoPrestamos : DbContext
{
    public DbSet<Usuario> Usuarios { get; set; }
    public DbSet<Prestamo> Prestamos { get; set; }

    public ContextoPrestamos(DbContextOptions<ContextoPrestamos> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.ToTable("Usuarios");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd(); 
            entity.Property(e => e.Nombre).HasColumnName("Nombre").IsRequired().HasMaxLength(255);
            entity.Property(e => e.Email).HasColumnName("Email").IsRequired().HasMaxLength(255);
            entity.Property(e => e.HashContrasena).HasColumnName("Password").IsRequired();
            entity.Property(e => e.Rol).HasColumnName("Rol").IsRequired().HasMaxLength(50);
            entity.Property(e => e.FechaCreacion).HasColumnName("FechaCreacion").IsRequired();
        });

        modelBuilder.Entity<Prestamo>(entity =>
        {
            entity.ToTable("Prestamos");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd(); 
            entity.Property(e => e.Monto).HasColumnType("decimal(18,2)");
            entity.Property(e => e.Plazo).IsRequired();
            entity.Property(e => e.Estado).IsRequired().HasMaxLength(50);
            entity.Property(e => e.FechaSolicitud).IsRequired();

            entity.HasOne(e => e.Usuario)
                .WithMany(u => u.Prestamos)
                .HasForeignKey(e => e.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}