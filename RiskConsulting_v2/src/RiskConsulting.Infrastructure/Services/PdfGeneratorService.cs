using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using RiskConsulting.Application.Common.Interfaces;
using RiskConsulting.Application.Formularios.Dtos;
using RiskConsulting.Application.Scoring.Dtos;

namespace RiskConsulting.Infrastructure.Services;

public class PdfGeneratorService : IPdfGeneratorService
{
    public Task<byte[]> GenerarReporteScoringAsync(
        ScoringResultDto     scoring,
        FormularioDetalleDto formulario,
        CancellationToken    ct = default)
    {
        var bytes = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.Letter);
                page.Margin(40);
                page.DefaultTextStyle(t => t.FontFamily(Fonts.Arial).FontSize(10));

                page.Header().Element(h => ComposeHeader(h));

                page.Content().Element(c =>
                    ComposeContent(c, scoring, formulario));

                page.Footer().BorderTop(1).BorderColor(Colors.Grey.Lighten2)
                    .PaddingTop(6).AlignCenter()
                    .Text("Documento generado automáticamente - Confidencial")
                    .FontSize(8).FontColor(Colors.Grey.Medium);
            });
        }).GeneratePdf();

        return Task.FromResult(bytes);
    }

    // ── Encabezado ────────────────────────────────────────────────────────────
    private static void ComposeHeader(IContainer container)
    {
        container.BorderBottom(2).BorderColor(Colors.Blue.Darken2)
            .PaddingBottom(8).Row(row =>
        {
            row.RelativeItem().Column(col =>
            {
                col.Item().Text("RISK CONSULTING")
                    .Bold().FontSize(18).FontColor(Colors.Blue.Darken2);
                col.Item().Text("Reporte de Evaluación de Riesgo KYC")
                    .FontSize(11).FontColor(Colors.Grey.Darken2);
            });

            row.ConstantItem(130).AlignRight().Column(col =>
            {
                col.Item().Text("Fecha de generación").FontSize(8).FontColor(Colors.Grey.Medium);
                col.Item().Text(DateTime.Now.ToString("dd/MM/yyyy HH:mm"))
                    .FontSize(9).Bold();
            });
        });
    }

    // ── Contenido ─────────────────────────────────────────────────────────────
    private static void ComposeContent(
        IContainer           container,
        ScoringResultDto     scoring,
        FormularioDetalleDto formulario)
    {
        container.PaddingTop(16).Column(col =>
        {
            col.Spacing(14);

            // Identificación del formulario
            col.Item().Element(c => ComposeIdentificacion(c, formulario));

            // Resultado global de scoring
            col.Item().Element(c => ComposeResultadoScoring(c, scoring));

            // Tabla de factores de riesgo
            col.Item().Element(c => ComposeTablaFactores(c, scoring));
        });
    }

    // ── Sección: identificación ───────────────────────────────────────────────
    private static void ComposeIdentificacion(IContainer container, FormularioDetalleDto f)
    {
        container.Border(1).BorderColor(Colors.Grey.Lighten2).Padding(10).Column(col =>
        {
            col.Item().Text("DATOS DE IDENTIFICACIÓN").Bold().FontSize(10)
                .FontColor(Colors.Blue.Darken2);
            col.Item().PaddingTop(6).Table(table =>
            {
                table.ColumnsDefinition(c =>
                {
                    c.RelativeColumn();
                    c.RelativeColumn();
                });

                void Fila(string label, string valor)
                {
                    table.Cell().Text(label).SemiBold().FontColor(Colors.Grey.Darken2);
                    table.Cell().Text(valor);
                }

                Fila("Tipo de formulario:", f.TipoFormulario);
                Fila("Tipo de persona:",    f.TipoPersona);
                Fila("Documento:",          f.Documento);
                Fila("Nombre / Razón Social:", f.NombreCompleto);
            });
        });
    }

    // ── Sección: resultado scoring ────────────────────────────────────────────
    private static void ComposeResultadoScoring(IContainer container, ScoringResultDto scoring)
    {
        var (bgColor, textColor) = scoring.NivelRiesgo switch
        {
            "BAJO"     => (Colors.Green.Lighten4,  Colors.Green.Darken3),
            "MEDIO"    => (Colors.Yellow.Lighten3, Colors.Orange.Darken3),
            "ALTO"     => (Colors.Orange.Lighten3, Colors.Orange.Darken4),
            "MUY_ALTO" => (Colors.Red.Lighten4,    Colors.Red.Darken4),
            _          => (Colors.Grey.Lighten3,   Colors.Grey.Darken3)
        };

        container.Background(bgColor).Border(1).BorderColor(textColor)
            .Padding(12).Row(row =>
        {
            row.RelativeItem().Column(col =>
            {
                col.Item().Text("CLASIFICACIÓN DE RIESGO").Bold().FontSize(9)
                    .FontColor(textColor);
                col.Item().Text(scoring.NivelRiesgo)
                    .Bold().FontSize(26).FontColor(textColor);
            });

            row.ConstantItem(160).AlignRight().Column(col =>
            {
                col.Item().Text($"Puntaje Total: {scoring.PuntajeTotal}")
                    .Bold().FontSize(15).FontColor(textColor);
                col.Item().PaddingTop(4).Text($"SAGRILAFT: {scoring.TotalSAGRILAFT}   PTEE: {scoring.TotalPTEE}")
                    .FontSize(9).FontColor(textColor);
                col.Item().PaddingTop(2).Text($"Calculado: {scoring.FechaCalculo:dd/MM/yyyy HH:mm}")
                    .FontSize(8).FontColor(Colors.Grey.Darken1);
            });
        });
    }

    // ── Sección: tabla de factores ────────────────────────────────────────────
    private static void ComposeTablaFactores(IContainer container, ScoringResultDto scoring)
    {
        container.Column(col =>
        {
            col.Item().PaddingBottom(6).Text("FACTORES DE RIESGO EVALUADOS")
                .Bold().FontSize(10).FontColor(Colors.Blue.Darken2);

            col.Item().Table(table =>
            {
                table.ColumnsDefinition(c =>
                {
                    c.RelativeColumn(3);
                    c.RelativeColumn(1);
                    c.RelativeColumn(4);
                });

                // Encabezado
                static void HeaderCell(IContainer c, string texto) =>
                    c.Background(Colors.Blue.Darken2).Padding(6)
                        .Text(texto).Bold().FontColor(Colors.White).FontSize(9);

                table.Header(h =>
                {
                    h.Cell().Element(c => HeaderCell(c, "Factor"));
                    h.Cell().Element(c => HeaderCell(c, "Puntos"));
                    h.Cell().Element(c => HeaderCell(c, "Descripción"));
                });

                var alterno = false;
                foreach (var factor in scoring.Factores)
                {
                    var bg = alterno ? Colors.Grey.Lighten4 : Colors.White;
                    var nivelColor = factor.Puntos switch
                    {
                        1 => Colors.Green.Darken2,
                        2 => Colors.Orange.Darken2,
                        3 => Colors.Red.Medium,
                        4 => Colors.Red.Darken4,
                        _ => Colors.Grey.Medium
                    };
                    var nivelLabel = factor.Puntos switch
                    {
                        1 => "BAJO",
                        2 => "MEDIO",
                        3 => "ALTO",
                        4 => "MUY ALTO",
                        _ => "N/A"
                    };

                    table.Cell().Background(bg).Padding(5).Text(factor.Factor);
                    table.Cell().Background(bg).Padding(5).AlignCenter()
                        .Text($"{nivelLabel}").Bold().FontColor(nivelColor);
                    table.Cell().Background(bg).Padding(5)
                        .Text(factor.Descripcion).FontColor(Colors.Grey.Darken2);

                    alterno = !alterno;
                }
            });
        });
    }
}
