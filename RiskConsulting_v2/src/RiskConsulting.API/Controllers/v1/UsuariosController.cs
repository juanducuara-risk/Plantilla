using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RiskConsulting.API.Common;
using RiskConsulting.API.Controllers.v1.Requests;
using RiskConsulting.Application.Usuarios.Commands.CambiarContrasenia;
using RiskConsulting.Application.Usuarios.Commands.CrearUsuario;
using RiskConsulting.Application.Usuarios.Commands.ToggleEstado;
using RiskConsulting.Application.Usuarios.Dtos;
using RiskConsulting.Application.Usuarios.Queries.GetUsuariosPaginados;

namespace RiskConsulting.API.Controllers.v1;

[Authorize]
[ApiController]
[Route("api/v1/[controller]")]
public sealed class UsuariosController : ControllerBase
{
    private readonly ISender _sender;

    public UsuariosController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [Authorize(Roles = "Administrador")]
    [ProducesResponseType(typeof(ApiResponse<UsuariosPaginadosResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetPaginados(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? filtro = null,
        CancellationToken ct = default)
    {
        var result = await _sender.Send(new GetUsuariosPaginadosQuery(page, pageSize, filtro), ct);
        return Ok(ApiResponse<UsuariosPaginadosResult>.Ok(result));
    }

    [HttpPost]
    [Authorize(Roles = "Administrador")]
    [ProducesResponseType(typeof(ApiResponse<UsuarioSummaryDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Crear(
        [FromBody] CrearUsuarioCommand command,
        CancellationToken ct = default)
    {
        var result = await _sender.Send(command, ct);
        return CreatedAtAction(nameof(GetPaginados),
            ApiResponse<UsuarioSummaryDto>.Ok(result, "Usuario creado exitosamente."));
    }

    [HttpPut("{id:int}/contrasenia")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> CambiarContrasenia(
        int id,
        [FromBody] CambiarContraseniaRequest request,
        CancellationToken ct = default)
    {
        var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(idClaim, out var idUsuarioActual) || idUsuarioActual != id)
            return Forbid();

        await _sender.Send(
            new CambiarContraseniaCommand(id, request.ContraseniaActual, request.ContraseniaNueva), ct);
        return NoContent();
    }

    [HttpPut("{id:int}/toggle-activo")]
    [Authorize(Roles = "Administrador")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ToggleActivo(
        int id,
        CancellationToken ct = default)
    {
        await _sender.Send(new ToggleEstadoCommand(id), ct);
        return NoContent();
    }
}
