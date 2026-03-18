using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RiskConsulting.API.Controllers.v1.Requests;
using RiskConsulting.Application.Common.Models;
using RiskConsulting.Application.Contrapartes.Commands.EditarContraparte;
using RiskConsulting.Application.Contrapartes.Commands.ResetearPasswordContraparte;
using RiskConsulting.Application.Contrapartes.Commands.ToggleActivoContraparte;
using RiskConsulting.Application.Contrapartes.Dtos;
using RiskConsulting.Application.Contrapartes.Queries.GetContrapartesPaginadas;

namespace RiskConsulting.API.Controllers.v1;

[Authorize(Roles = "Administrador")]
[ApiController]
[Route("api/v1/contrapartes")]
public sealed class ContrapartesController : ControllerBase
{
    private readonly ISender _sender;

    public ContrapartesController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<ContrapartesPaginadasResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetPaginadas(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? filtro = null,
        CancellationToken ct = default)
    {
        var result = await _sender.Send(new GetContrapartesPaginadasQuery(page, pageSize, filtro), ct);
        return Ok(ApiResponse.Ok(result));
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<ContraparteDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Editar(
        int id,
        [FromBody] EditarContraparteRequest request,
        CancellationToken ct = default)
    {
        var result = await _sender.Send(
            new EditarContraparteCommand(id, request.Nombres, request.Apellidos, request.Email), ct);
        return Ok(ApiResponse.Ok(result));
    }

    [HttpPut("{id:int}/toggle-activo")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ToggleActivo(int id, CancellationToken ct = default)
    {
        await _sender.Send(new ToggleActivoContraparteCommand(id), ct);
        return NoContent();
    }

    [HttpPut("{id:int}/resetear-password")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ResetearPassword(
        int id,
        [FromBody] ResetearPasswordContraparteRequest request,
        CancellationToken ct = default)
    {
        await _sender.Send(new ResetearPasswordContraparteCommand(id, request.NuevoPassword), ct);
        return NoContent();
    }
}
