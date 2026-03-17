using RiskConsulting.Application.Scoring.Dtos;

namespace RiskConsulting.Application.Common.Interfaces;

public interface IScoringPdfService
{
    byte[] Generar(ScoringRiesgoDto scoring, string nombreCliente, string documento);
}
