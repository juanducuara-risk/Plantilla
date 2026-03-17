using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RiskConsulting.Application.Common.Interfaces;
using RiskConsulting.Application.Common.Models;
using RiskConsulting.Application.Formularios.Dtos;
using RiskConsulting.Application.Scoring.Commands.CalcularScoring;
using RiskConsulting.Application.Scoring.Dtos;
using RiskConsulting.Application.Scoring.Queries.GetScoringPorFormulario;
using RiskConsulting.Domain.Interfaces;

namespace RiskConsulting.API.Controllers.v1;

[Authorize]
[ApiController]
[Route("api/v1/[controller]")]
public class ScoringController : ControllerBase
{
    private readonly ISender              _sender;
    private readonly IPdfGeneratorService _pdfService;
    private readonly IScoringRepository   _scoringRepo;
    private readonly IFormularioRepository _formularioRepo;

    public ScoringController(
        ISender              sender,
        IPdfGeneratorService pdfService,
        IScoringRepository   scoringRepo,
        IFormularioRepository formularioRepo)
    {
        _sender         = sender;
        _pdfService     = pdfService;
        _scoringRepo    = scoringRepo;
        _formularioRepo = formularioRepo;
    }

    /// <summary>Calcula y persiste el scoring de riesgo de un formulario.</summary>
    [HttpPost("{idFormulario:int}/calcular")]
    public async Task<ActionResult<ApiResponse<ScoringResultDto>>> Calcular(
        int idFormulario,
        [FromBody] CalcularScoringRequest request,
        CancellationToken ct)
    {
        var cmd = new CalcularScoringCommand(
            idFormulario,
            request.MesesMercado,
            request.Nacionalidad,
            request.AnalisisPEP,
            request.ListasInternacionales,
            request.PrensaNegativa,
            request.ActividadEconomica,
            request.TipoSociedad,
            request.Ciudad);

        var result = await _sender.Send(cmd, ct);
        return Ok(ApiResponse.Ok(result));
    }

    /// <summary>Genera y descarga el reporte PDF del scoring usando QuestPDF.</summary>
    [HttpGet("{idFormulario:int}/reporte-pdf")]
    public async Task<IActionResult> GenerarReportePdf(int idFormulario, CancellationToken ct)
    {
        var formularioEntity = await _formularioRepo.GetByIdAsync(idFormulario, ct);
        if (formularioEntity is null)
            return NotFound(ApiResponse.Fail<object>("FORMULARIO_NOT_FOUND",
                $"No se encontró el formulario {idFormulario}."));

        var scoringEntity = await _scoringRepo.GetByFormularioAsync(idFormulario, ct);
        if (scoringEntity is null)
            return NotFound(ApiResponse.Fail<object>("SCORING_NOT_FOUND",
                $"No existe scoring calculado para el formulario {idFormulario}. Calcúlelo primero."));

        var formularioDto = FormularioDetalleDto.FromEntity(formularioEntity);

        var scoringDto = new ScoringResultDto
        {
            IdFormulario   = scoringEntity.IdFormulario,
            PuntajeTotal   = scoringEntity.TotalRiesgo,
            NivelRiesgo    = NivelLabel(scoringEntity.TotalRiesgo),
            TotalSAGRILAFT = scoringEntity.TotalSAGRILAFT,
            TotalPTEE      = scoringEntity.TotalPTEE,
            Factores =
            [
                new("Nacionalidad",           Math.Max(scoringEntity.NacionalidadSAGRILAFT,          scoringEntity.NacionalidadPTEE),          "Riesgo por país de origen/domicilio"),
                new("Análisis PEP",           Math.Max(scoringEntity.AnalisisPEPSAGRILAFT,           scoringEntity.AnalisisPEPPTEE),           "Persona Expuesta Políticamente"),
                new("Listas Internacionales", Math.Max(scoringEntity.ListasInternacionalesSAGRILAFT,  scoringEntity.ListasInternacionalesPTEE),  "Coincidencias en listas de control"),
                new("Prensa Negativa",        Math.Max(scoringEntity.PrensaNegativaSAGRILAFT,         scoringEntity.PrensaNegativaPTEE),         "Menciones negativas en medios"),
                new("Actividad Económica",    Math.Max(scoringEntity.ActividadEconomicaSAGRILAFT,     scoringEntity.ActividadEconomicaPTEE),     "Código CIIU de la actividad"),
                new("Antigüedad",             Math.Max(scoringEntity.AntiguedadSAGRILAFT,            scoringEntity.AntiguedadPTEE),            "Tiempo en el mercado"),
                new("Tipo Sociedad",          Math.Max(scoringEntity.TipoSociedadSAGRILAFT,          scoringEntity.TipoSociedadPTEE),          "Estructura societaria"),
                new("Ciudad",                 Math.Max(scoringEntity.CiudadSAGRILAFT,                scoringEntity.CiudadPTEE),                "Riesgo por zona geográfica"),
            ],
            FechaCalculo = scoringEntity.FechaCalculo
        };

        var bytes = await _pdfService.GenerarReporteScoringAsync(scoringDto, formularioDto, ct);
        return File(bytes, "application/pdf", $"reporte-kyc-{idFormulario}.pdf");
    }

    private static string NivelLabel(int nivel) => nivel switch
    {
        1 => "BAJO",
        2 => "MEDIO",
        3 => "ALTO",
        4 => "MUY_ALTO",
        _ => "N/A"
    };
}
