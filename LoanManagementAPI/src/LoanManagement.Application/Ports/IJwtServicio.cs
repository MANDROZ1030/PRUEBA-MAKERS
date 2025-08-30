using System.Security.Claims;
using LoanManagement.Domain.Entities;

namespace LoanManagement.Application.Ports;

public interface IJwtServicio
{
    string GenerarToken(Usuario usuario);
}