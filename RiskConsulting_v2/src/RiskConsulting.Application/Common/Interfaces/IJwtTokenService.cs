using System.Security.Claims;
using RiskConsulting.Domain.Enums;

namespace RiskConsulting.Application.Common.Interfaces;

public interface IJwtTokenService
{
    string GenerarAccessToken(int idUsuario, string nombreCompleto, string email, RolEnum rol);
    string GenerarRefreshToken();
    ClaimsPrincipal? ObtenerClaimsDelToken(string token);
}
