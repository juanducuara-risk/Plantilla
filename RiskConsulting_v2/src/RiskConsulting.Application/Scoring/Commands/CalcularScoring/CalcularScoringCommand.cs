using MediatR;
using RiskConsulting.Application.Scoring.Dtos;

namespace RiskConsulting.Application.Scoring.Commands.CalcularScoring;

/// <summary>
/// Calcula y persiste el scoring de riesgo de un formulario.
/// Las dimensiones que dependen de tablas aún no migradas (Pais, Ciudad, CIIU,
/// RiesgoListas) se reciben como parámetros hasta que esas tablas estén disponibles.
/// </summary>
public record CalcularScoringCommand(
    int IdFormulario,
    int MesesMercado,

    // Dimensiones que vendrán de tablas de catálogo (Pais, Ciudad, CIIU, etc.)
    // Por ahora se pasan explícitamente desde el cliente o el contexto de negocio.
    ScoringDimensionDto Nacionalidad,
    ScoringDimensionDto AnalisisPEP,
    ScoringDimensionDto ListasInternacionales,
    ScoringDimensionDto PrensaNegativa,
    ScoringDimensionDto ActividadEconomica,
    ScoringDimensionDto TipoSociedad,
    ScoringDimensionDto Ciudad
) : IRequest<ScoringResultDto>;
