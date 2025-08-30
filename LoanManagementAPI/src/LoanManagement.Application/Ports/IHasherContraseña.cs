namespace LoanManagement.Application.Ports;

public interface IHasherContrasena
{
    string Hashear(string contrasena);
    bool Verificar(string contrasena, string hash);
}