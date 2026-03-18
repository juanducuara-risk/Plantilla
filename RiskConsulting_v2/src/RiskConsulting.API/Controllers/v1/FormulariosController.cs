using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RiskConsulting.Application.Common.Models;
using RiskConsulting.API.Controllers.v1.Requests;
using RiskConsulting.Application.Formularios.Commands.AprobarFormulario;
using RiskConsulting.Application.Formularios.Commands.AutoGuardarFormulario;
using RiskConsulting.Application.Formularios.Commands.CorregirFormulario;
using RiskConsulting.Application.Formularios.Commands.CrearFormulario;
using RiskConsulting.Application.Formularios.Commands.DevolverAContraparte;
using RiskConsulting.Application.Formularios.Commands.EnviarARevision;
using RiskConsulting.Application.Formularios.Commands.RechazarFormulario;
using RiskConsulting.Application.Formularios.Dtos;
using RiskConsulting.Application.Formularios.Queries.GetFormularioPorId;
using RiskConsulting.Application.Formularios.Queries.GetFormulariosUsuario;
using RiskConsulting.Application.Formularios.Queries.GetHistorialEstados;
using RiskConsulting.Domain.Enums;

namespace RiskConsulting.API.Controllers.v1;

[Authorize]
[ApiController]
[Route("api/v1/[controller]")]
public sealed class FormulariosController : ControllerBase
{
    private readonly ISender _sender;

    public FormulariosController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<List<FormularioSummaryDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetFormularios(
        [FromQuery] int? idEstadoFiltro = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken ct = default)
    {
        var (idUsuario, idRol) = ExtraerClaims();

        var result = await _sender.Send(
            new GetFormulariosUsuarioQuery(idUsuario, idRol, idEstadoFiltro, page, pageSize), ct);

        return Ok(ApiResponse.Ok(result));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<FormularioDetalleDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPorId(int id, CancellationToken ct = default)
    {
        var (idUsuario, idRol) = ExtraerClaims();

        var result = await _sender.Send(
            new GetFormularioPorIdQuery(id, idUsuario, idRol), ct);

        return Ok(ApiResponse.Ok(result));
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<FormularioSummaryDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Crear(
        [FromBody] CrearFormularioRequest request,
        CancellationToken ct = default)
    {
        var (idUsuario, _) = ExtraerClaims();

        var result = await _sender.Send(
            new CrearFormularioCommand(
                request.IdTipoFormulario,
                request.IdTipoPersona,
                request.Documento,
                request.IdTipoDocumento,
                idUsuario), ct);

        return CreatedAtAction(
            nameof(GetPorId),
            new { id = result.IdFormulario },
            ApiResponse.Ok(result));
    }

    [HttpPatch("{id:int}/enviar-revision")]
    [ProducesResponseType(typeof(ApiResponse<FormularioSummaryDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> EnviarARevision(int id, CancellationToken ct = default)
    {
        var (idUsuario, _) = ExtraerClaims();

        var result = await _sender.Send(new EnviarARevisionCommand(id, idUsuario), ct);

        return Ok(ApiResponse.Ok(result));
    }

    [HttpPatch("{id:int}/aprobar")]
    [ProducesResponseType(typeof(ApiResponse<FormularioSummaryDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Aprobar(int id, CancellationToken ct = default)
    {
        var (idUsuario, idRol) = ExtraerClaims();

        var result = await _sender.Send(new AprobarFormularioCommand(id, idUsuario, idRol), ct);

        return Ok(ApiResponse.Ok(result));
    }

    [HttpPatch("{id:int}/rechazar")]
    [ProducesResponseType(typeof(ApiResponse<FormularioSummaryDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Rechazar(
        int id,
        [FromBody] RechazarFormularioRequest request,
        CancellationToken ct = default)
    {
        var (idUsuario, _) = ExtraerClaims();

        var result = await _sender.Send(
            new RechazarFormularioCommand(id, idUsuario, request.MotivoRechazo), ct);

        return Ok(ApiResponse.Ok(result));
    }

    [HttpPatch("{id:int}/auto-guardar")]
    [ProducesResponseType(typeof(ApiResponse<FormularioSummaryDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> AutoGuardar(
        int id,
        [FromBody] AutoGuardarFormularioRequest request,
        CancellationToken ct = default)
    {
        var (idUsuario, _) = ExtraerClaims();

        var result = await _sender.Send(new AutoGuardarFormularioCommand(
            id, idUsuario,
            // Persona Natural
            request.PrimerNombre, request.SegundoNombre, request.PrimerApellido, request.SegundoApellido,
            request.FechaNacimiento, request.LugarNacimiento, request.IdPaisNacionalidad,
            request.IdEstadoCivil, request.IdProfesion, request.Cargo, request.EmailPersona, request.Telefono,
            // Persona Jurídica
            request.RazonSocial, request.NombreComercial, request.FechaConstitucion,
            request.IdPaisConstitucion, request.IdCiiu, request.TipoSociedad,
            request.EmailJuridica, request.TelefonoJuridico, request.DireccionPrincipal,
            // Información Financiera
            request.IngresosMensuales, request.EgresosMensuales,
            request.TotalActivos, request.TotalPasivos, request.Patrimonio,
            request.ActividadEconomica, request.FuenteIngresos,
            request.RealizaOperacionesMonedaExtranjera, request.MonedaExtranjera, request.MontoOperacionesME,
            request.RealizaOperacionesEfectivo, request.MontoOperacionesEfectivo,
            // Información PEP
            request.EsPep, request.CargoPep, request.EntidadPep, request.TieneFamiliaresPep), ct);

        return Ok(ApiResponse.Ok(result));
    }

    [HttpPatch("{id:int}/devolver-contraparte")]
    [ProducesResponseType(typeof(ApiResponse<FormularioSummaryDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DevolverAContraparte(
        int id,
        [FromBody] DevolverAContraparteRequest request,
        CancellationToken ct = default)
    {
        var (idUsuario, idRol) = ExtraerClaims();

        var result = await _sender.Send(
            new DevolverAContraparteCommand(id, idUsuario, idRol, request.ObservacionDevolucion), ct);

        return Ok(ApiResponse.Ok(result));
    }

    [HttpPatch("{id:int}/corregir")]
    [ProducesResponseType(typeof(ApiResponse<FormularioSummaryDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Corregir(int id, CancellationToken ct = default)
    {
        var (idUsuario, _) = ExtraerClaims();

        var result = await _sender.Send(new CorregirFormularioCommand(id, idUsuario), ct);

        return Ok(ApiResponse.Ok(result));
    }

    [HttpGet("{id:int}/historial")]
    [ProducesResponseType(typeof(ApiResponse<List<HistorialEstadoDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetHistorial(int id, CancellationToken ct = default)
    {
        var (idUsuario, idRol) = ExtraerClaims();

        var result = await _sender.Send(new GetHistorialEstadosQuery(id, idUsuario, idRol), ct);

        return Ok(ApiResponse.Ok(result));
    }

    // ── helpers ────────────────────────────────────────────────────────────────

    private (int IdUsuario, int IdRol) ExtraerClaims()
    {
        var idStr  = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var rolStr = User.FindFirstValue(ClaimTypes.Role)!;

        return (int.Parse(idStr), (int)Enum.Parse<RolEnum>(rolStr));
    }
}
