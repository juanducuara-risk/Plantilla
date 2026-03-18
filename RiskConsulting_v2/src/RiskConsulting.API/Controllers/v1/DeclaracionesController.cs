using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RiskConsulting.API.Controllers.v1.Requests;
using RiskConsulting.Application.Common.Models;
using RiskConsulting.Application.Declaraciones.Commands.AceptarDeclaraciones;
using RiskConsulting.Application.Declaraciones.Commands.CrearDeclaracion;
using RiskConsulting.Application.Declaraciones.Commands.EditarDeclaracion;
using RiskConsulting.Application.Declaraciones.Dtos;
using RiskConsulting.Application.Declaraciones.Queries.GetDeclaracionesActivas;

namespace RiskConsulting.API.Controllers.v1;

[Authorize]
[ApiController]
[Route("api/v1/declaraciones")]
public sealed class DeclaracionesController : ControllerBase
{
    private readonly ISender _sender;

    public DeclaracionesController(ISender sender)
    {
        _sender = sender;
    }

    /// <summary>Retorna todas las declaraciones activas. Disponible para todos los roles autenticados.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<List<TipoDeclaracionDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetActivas(CancellationToken ct = default)
    {
        var result = await _sender.Send(new GetDeclaracionesActivasQuery(), ct);
        return Ok(ApiResponse.Ok(result));
    }

    [HttpPost]
    [Authorize(Roles = "Administrador")]
    [ProducesResponseType(typeof(ApiResponse<TipoDeclaracionDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Crear(
        [FromBody] CrearDeclaracionRequest request,
        CancellationToken ct = default)
    {
        var result = await _sender.Send(
            new CrearDeclaracionCommand(request.Titulo, request.Descripcion, request.EsObligatoria, request.Orden), ct);
        return CreatedAtAction(nameof(GetActivas), ApiResponse.Ok(result));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Administrador")]
    [ProducesResponseType(typeof(ApiResponse<TipoDeclaracionDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Editar(
        int id,
        [FromBody] EditarDeclaracionRequest request,
        CancellationToken ct = default)
    {
        var result = await _sender.Send(
            new EditarDeclaracionCommand(id, request.Titulo, request.Descripcion,
                request.EsObligatoria, request.Activa, request.Orden), ct);
        return Ok(ApiResponse.Ok(result));
    }

    /// <summary>Contraparte acepta declaraciones sobre su formulario.</summary>
    [HttpPost("formulario/{idFormulario:int}/aceptar")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Aceptar(
        int idFormulario,
        [FromBody] AceptarDeclaracionesRequest request,
        CancellationToken ct = default)
    {
        var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(idClaim, out var idUsuario))
            return Unauthorized();

        await _sender.Send(
            new AceptarDeclaracionesCommand(idFormulario, idUsuario, request.IdsDeclaraciones), ct);
        return NoContent();
    }
}
