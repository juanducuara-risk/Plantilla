namespace RiskConsulting.Application.Auth.Dtos;

public sealed record AuthResponseDto(
    string AccessToken,
    string RefreshToken,
    DateTime AccessTokenExpira,
    UsuarioPerfilDto Perfil);
