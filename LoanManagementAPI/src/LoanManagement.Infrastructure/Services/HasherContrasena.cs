using BCrypt.Net;
using LoanManagement.Application.Ports;

namespace LoanManagement.Infrastructure.Services;

public class HasherContrasena : IHasherContrasena
{
    public string Hashear(string contrasena) => BCrypt.Net.BCrypt.HashPassword(contrasena);
    public bool Verificar(string contrasena, string hash) => BCrypt.Net.BCrypt.Verify(contrasena, hash);
}