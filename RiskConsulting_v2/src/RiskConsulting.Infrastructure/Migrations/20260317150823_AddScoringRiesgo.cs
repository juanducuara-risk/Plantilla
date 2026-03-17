using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RiskConsulting.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddScoringRiesgo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ScoringRiesgo",
                columns: table => new
                {
                    IdScoring = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdFormulario = table.Column<int>(type: "int", nullable: false),
                    NacionalidadSAGRILAFT = table.Column<int>(type: "int", nullable: false),
                    NacionalidadPTEE = table.Column<int>(type: "int", nullable: false),
                    AnalisisPEPSAGRILAFT = table.Column<int>(type: "int", nullable: false),
                    AnalisisPEPPTEE = table.Column<int>(type: "int", nullable: false),
                    ListasInternacionalesSAGRILAFT = table.Column<int>(type: "int", nullable: false),
                    ListasInternacionalesPTEE = table.Column<int>(type: "int", nullable: false),
                    PrensaNegativaSAGRILAFT = table.Column<int>(type: "int", nullable: false),
                    PrensaNegativaPTEE = table.Column<int>(type: "int", nullable: false),
                    ActividadEconomicaSAGRILAFT = table.Column<int>(type: "int", nullable: false),
                    ActividadEconomicaPTEE = table.Column<int>(type: "int", nullable: false),
                    AntiguedadSAGRILAFT = table.Column<int>(type: "int", nullable: false),
                    AntiguedadPTEE = table.Column<int>(type: "int", nullable: false),
                    TipoSociedadSAGRILAFT = table.Column<int>(type: "int", nullable: false),
                    TipoSociedadPTEE = table.Column<int>(type: "int", nullable: false),
                    CiudadSAGRILAFT = table.Column<int>(type: "int", nullable: false),
                    CiudadPTEE = table.Column<int>(type: "int", nullable: false),
                    TotalSAGRILAFT = table.Column<int>(type: "int", nullable: false),
                    TotalPTEE = table.Column<int>(type: "int", nullable: false),
                    TotalRiesgo = table.Column<int>(type: "int", nullable: false),
                    FechaCalculo = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScoringRiesgo", x => x.IdScoring);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ScoringRiesgo_IdFormulario",
                table: "ScoringRiesgo",
                column: "IdFormulario",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ScoringRiesgo");
        }
    }
}
