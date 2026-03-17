using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RiskConsulting.Application.Auth.Commands.Login;
using RiskConsulting.Application.Auth.Commands.RefreshToken;
using RiskConsulting.Application.Auth.Dtos;
using RiskConsulting.Application.Common.Models;
using RiskConsulting.Domain.Interfaces;

namespace RiskConsulting.API.Controllers.v1;

[ApiController]
[Route("api/v1/auth")]
public class AuthController : ControllerBase
{
    private readonly ISender _sender;
    private readonly IRefreshTokenRepository _refreshTokenRepository;

    public AuthController(ISender sender, IRefreshTokenRepository refreshTokenRepository)
    {
        _sender = sender;
        _refreshTokenRepository = refreshTokenRepository;
    }

    [AllowAnonymous]
    [HttpPost("login")]
    [ProducesResponseType(typeof(ApiResponse<AuthResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login(
        [FromBody] LoginCommand command,
        CancellationToken ct)
    {
        var result = await _sender.Send(command, ct);
        return Ok(ApiResponse.Ok(result));
    }

    [AllowAnonymous]
    [HttpPost("refresh")]
    [ProducesResponseType(typeof(ApiResponse<AuthResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Refresh(
        [FromBody] RefreshTokenCommand command,
        CancellationToken ct)
    {
        var result = await _sender.Send(command, ct);
        return Ok(ApiResponse.Ok(result));
    }

    [Authorize]
    [HttpPost("logout")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Logout(CancellationToken ct)
    {
        var idUsuarioStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (idUsuarioStr is null || !int.TryParse(idUsuarioStr, out var idUsuario))
            return Unauthorized();

        await _refreshTokenRepository.RevokeAllByUsuarioAsync(idUsuario, ct);
        return NoContent();
    }
}
