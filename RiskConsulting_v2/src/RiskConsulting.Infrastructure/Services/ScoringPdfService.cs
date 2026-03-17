using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using RiskConsulting.Application.Common.Interfaces;
using RiskConsulting.Application.Scoring.Dtos;

namespace RiskConsulting.Infrastructure.Services;

public class ScoringPdfService : IScoringPdfService
{
    public byte[] Generar(ScoringRiesgoDto scoring, string nombreCliente, string documento)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.Letter);
                page.Margin(40);
                page.DefaultTextStyle(t => t.FontSize(10));

                page.Header().Element(ComposeHeader);

                page.Content().Element(content =>
                    ComposeContent(content, scoring, nombreCliente, documento));

                page.Footer().AlignCenter().Text(x =>
                {
                    x.Span("RiskConsulting © ").FontSize(8);
                    x.Span(DateTime.Now.Year.ToString()).FontSize(8);
                    x.Span("  |  Página ").FontSize(8);
                    x.CurrentPageNumber().FontSize(8);
                    x.Span(" de ").FontSize(8);
                    x.TotalPages().FontSize(8);
                });
            });
        }).GeneratePdf();
    }

    private static void ComposeHeader(IContainer container)
    {
        container.Row(row =>
        {
            row.RelativeItem().Column(col =>
            {
                col.Item().Text("REPORTE DE CALIFICACIÓN DE RIESGO")
                    .Bold().FontSize(14);
                col.Item().Text("Sistema KYC — RiskConsulting")
                    .FontSize(9).FontColor(Colors.Grey.Medium);
            });

            row.ConstantItem(120).AlignRight().Text(DateTime.Now.ToString("dd/MM/yyyy"))
                .FontSize(9).FontColor(Colors.Grey.Medium);
        });
    }

    private static void ComposeContent(
        IContainer container,
        ScoringRiesgoDto scoring,
        string nombreCliente,
        string documento)
    {
        container.Column(col =>
        {
            col.Spacing(10);

            // Datos del cliente
            col.Item().Border(1).BorderColor(Colors.Grey.Lighten2).Padding(8).Column(info =>
            {
                info.Item().Text("DATOS DEL CLIENTE").Bold().FontSize(10);
                info.Item().Row(r =>
                {
                    r.RelativeItem().Text($"Nombre / Razón Social: {nombreCliente}");
                    r.RelativeItem().Text($"Documento: {documento}");
                });
                info.Item().Row(r =>
                {
                    r.RelativeItem().Text($"Formulario N°: {scoring.IdFormulario}");
                    r.RelativeItem().Text($"Fecha de cálculo: {scoring.FechaCalculo:dd/MM/yyyy HH:mm}");
                });
            });

            // Resultado global
            var colorRiesgo = scoring.NivelRiesgo switch
            {
                "BAJO"    => Colors.Green.Medium,
                "MEDIO"   => Colors.Orange.Medium,
                "ALTO"    => Colors.Red.Medium,
                "CRITICO" => Colors.Red.Darken4,
                _         => Colors.Grey.Medium
            };

            col.Item().Background(colorRiesgo).Padding(10).Row(r =>
            {
                r.RelativeItem().Text($"NIVEL DE RIESGO: {scoring.NivelRiesgo}")
                    .Bold().FontSize(13).FontColor(Colors.White);
                r.ConstantItem(200).AlignRight().Column(c =>
                {
                    c.Item().Text($"SAGRILAFT: {scoring.TotalSAGRILAFT}  |  PTEE: {scoring.TotalPTEE}")
                        .FontColor(Colors.White).FontSize(10);
                });
            });

            // Tabla de dimensiones
            col.Item().Table(table =>
            {
                table.ColumnsDefinition(cols =>
                {
                    cols.RelativeColumn(3);
                    cols.RelativeColumn(2);
                    cols.RelativeColumn(2);
                });

                // Encabezado
                table.Header(header =>
                {
                    header.Cell().Background(Colors.Grey.Darken2).Padding(5)
                        .Text("VARIABLE").Bold().FontColor(Colors.White);
                    header.Cell().Background(Colors.Grey.Darken2).Padding(5).AlignCenter()
                        .Text("SAGRILAFT").Bold().FontColor(Colors.White);
                    header.Cell().Background(Colors.Grey.Darken2).Padding(5).AlignCenter()
                        .Text("PTEE").Bold().FontColor(Colors.White);
                });

                var filas = new[]
                {
                    ("Nacionalidad",           scoring.Nacionalidad),
                    ("Análisis PEP",           scoring.AnalisisPEP),
                    ("Listas Internacionales", scoring.ListasInternacionales),
                    ("Prensa Negativa",        scoring.PrensaNegativa),
                    ("Actividad Económica",    scoring.ActividadEconomica),
                    ("Antigüedad",             scoring.Antiguedad),
                    ("Tipo Sociedad",          scoring.TipoSociedad),
                    ("Ciudad",                 scoring.Ciudad),
                };

                var alterno = false;
                foreach (var (nombre, dim) in filas)
                {
                    var bg = alterno ? Colors.Grey.Lighten4 : Colors.White;
                    table.Cell().Background(bg).Padding(4).Text(nombre);
                    table.Cell().Background(bg).Padding(4).AlignCenter()
                        .Text(NivelLabel(dim.Sagrilaft)).FontColor(ColorPorNivel(dim.Sagrilaft));
                    table.Cell().Background(bg).Padding(4).AlignCenter()
                        .Text(NivelLabel(dim.Ptee)).FontColor(ColorPorNivel(dim.Ptee));
                    alterno = !alterno;
                }

                // Totales
                table.Cell().Background(Colors.Grey.Lighten2).Padding(4).Text("TOTAL").Bold();
                table.Cell().Background(Colors.Grey.Lighten2).Padding(4).AlignCenter()
                    .Text(NivelLabel(scoring.TotalSAGRILAFT)).Bold()
                    .FontColor(ColorPorNivel(scoring.TotalSAGRILAFT));
                table.Cell().Background(Colors.Grey.Lighten2).Padding(4).AlignCenter()
                    .Text(NivelLabel(scoring.TotalPTEE)).Bold()
                    .FontColor(ColorPorNivel(scoring.TotalPTEE));
            });
        });
    }

    private static string NivelLabel(int nivel) => nivel switch
    {
        1 => "BAJO",
        2 => "MEDIO",
        3 => "ALTO",
        4 => "CRITICO",
        _ => "N/A"
    };

    private static string ColorPorNivel(int nivel) => nivel switch
    {
        1 => Colors.Green.Darken2,
        2 => Colors.Orange.Darken2,
        3 => Colors.Red.Medium,
        4 => Colors.Red.Darken4,
        _ => Colors.Grey.Medium
    };
}
