using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RiskConsulting.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddDeclaraciones : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TipoSociedad",
                table: "PersonaJuridica",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "InformacionFinancieraIdInfoFinanciera",
                table: "FormularioDatosBasicos",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "InformacionPepIdInfoPep",
                table: "FormularioDatosBasicos",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Accionista",
                columns: table => new
                {
                    IdAccionista = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdFormulario = table.Column<int>(type: "int", nullable: false),
                    NombreCompleto = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Documento = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    IdTipoDocumento = table.Column<int>(type: "int", nullable: false),
                    PorcentajeParticipacion = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                    EsRepresentanteLegal = table.Column<bool>(type: "bit", nullable: false),
                    Cargo = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Accionista", x => x.IdAccionista);
                    table.ForeignKey(
                        name: "FK_Accionista_FormularioDatosBasicos_IdFormulario",
                        column: x => x.IdFormulario,
                        principalTable: "FormularioDatosBasicos",
                        principalColumn: "IdFormulario",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BeneficiarioFinal",
                columns: table => new
                {
                    IdBeneficiario = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdFormulario = table.Column<int>(type: "int", nullable: false),
                    NombreCompleto = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Documento = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    IdTipoDocumento = table.Column<int>(type: "int", nullable: false),
                    PorcentajeControl = table.Column<decimal>(type: "decimal(5,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BeneficiarioFinal", x => x.IdBeneficiario);
                    table.ForeignKey(
                        name: "FK_BeneficiarioFinal_FormularioDatosBasicos_IdFormulario",
                        column: x => x.IdFormulario,
                        principalTable: "FormularioDatosBasicos",
                        principalColumn: "IdFormulario",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HistorialEstadoFormulario",
                columns: table => new
                {
                    IdHistorial = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdFormulario = table.Column<int>(type: "int", nullable: false),
                    EstadoAnterior = table.Column<int>(type: "int", nullable: false),
                    EstadoNuevo = table.Column<int>(type: "int", nullable: false),
                    IdUsuario = table.Column<int>(type: "int", nullable: true),
                    NombreUsuario = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    FechaCambio = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Observacion = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HistorialEstadoFormulario", x => x.IdHistorial);
                    table.ForeignKey(
                        name: "FK_HistorialEstadoFormulario_FormularioDatosBasicos_IdFormulario",
                        column: x => x.IdFormulario,
                        principalTable: "FormularioDatosBasicos",
                        principalColumn: "IdFormulario",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "InformacionFinanciera",
                columns: table => new
                {
                    IdInfoFinanciera = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdFormulario = table.Column<int>(type: "int", nullable: false),
                    IngresosMensuales = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    EgresosMensuales = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TotalActivos = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TotalPasivos = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Patrimonio = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ActividadEconomica = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    FuenteIngresos = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    RealizaOperacionesMonedaExtranjera = table.Column<bool>(type: "bit", nullable: false),
                    MonedaExtranjera = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    MontoOperacionesME = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    RealizaOperacionesEfectivo = table.Column<bool>(type: "bit", nullable: false),
                    MontoOperacionesEfectivo = table.Column<decimal>(type: "decimal(18,2)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InformacionFinanciera", x => x.IdInfoFinanciera);
                    table.ForeignKey(
                        name: "FK_InformacionFinanciera_FormularioDatosBasicos_IdFormulario",
                        column: x => x.IdFormulario,
                        principalTable: "FormularioDatosBasicos",
                        principalColumn: "IdFormulario",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "InformacionPep",
                columns: table => new
                {
                    IdInfoPep = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdFormulario = table.Column<int>(type: "int", nullable: false),
                    EsPep = table.Column<bool>(type: "bit", nullable: false),
                    CargoPep = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    EntidadPep = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    TieneFamiliaresPep = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InformacionPep", x => x.IdInfoPep);
                    table.ForeignKey(
                        name: "FK_InformacionPep_FormularioDatosBasicos_IdFormulario",
                        column: x => x.IdFormulario,
                        principalTable: "FormularioDatosBasicos",
                        principalColumn: "IdFormulario",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TipoDeclaracion",
                columns: table => new
                {
                    IdTipoDeclaracion = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Titulo = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    EsObligatoria = table.Column<bool>(type: "bit", nullable: false),
                    Activa = table.Column<bool>(type: "bit", nullable: false),
                    Orden = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TipoDeclaracion", x => x.IdTipoDeclaracion);
                });

            migrationBuilder.CreateTable(
                name: "FamiliarPep",
                columns: table => new
                {
                    IdFamiliarPep = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdInfoPep = table.Column<int>(type: "int", nullable: false),
                    NombreCompleto = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Documento = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Parentesco = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CargoPep = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FamiliarPep", x => x.IdFamiliarPep);
                    table.ForeignKey(
                        name: "FK_FamiliarPep_InformacionPep_IdInfoPep",
                        column: x => x.IdInfoPep,
                        principalTable: "InformacionPep",
                        principalColumn: "IdInfoPep",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DeclaracionFormulario",
                columns: table => new
                {
                    IdDeclaracionFormulario = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdFormulario = table.Column<int>(type: "int", nullable: false),
                    IdTipoDeclaracion = table.Column<int>(type: "int", nullable: false),
                    Aceptada = table.Column<bool>(type: "bit", nullable: false),
                    FechaAceptacion = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeclaracionFormulario", x => x.IdDeclaracionFormulario);
                    table.ForeignKey(
                        name: "FK_DeclaracionFormulario_FormularioDatosBasicos_IdFormulario",
                        column: x => x.IdFormulario,
                        principalTable: "FormularioDatosBasicos",
                        principalColumn: "IdFormulario",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DeclaracionFormulario_TipoDeclaracion_IdTipoDeclaracion",
                        column: x => x.IdTipoDeclaracion,
                        principalTable: "TipoDeclaracion",
                        principalColumn: "IdTipoDeclaracion",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_FormularioDatosBasicos_InformacionFinancieraIdInfoFinanciera",
                table: "FormularioDatosBasicos",
                column: "InformacionFinancieraIdInfoFinanciera");

            migrationBuilder.CreateIndex(
                name: "IX_FormularioDatosBasicos_InformacionPepIdInfoPep",
                table: "FormularioDatosBasicos",
                column: "InformacionPepIdInfoPep");

            migrationBuilder.CreateIndex(
                name: "IX_Accionista_IdFormulario",
                table: "Accionista",
                column: "IdFormulario");

            migrationBuilder.CreateIndex(
                name: "IX_BeneficiarioFinal_IdFormulario",
                table: "BeneficiarioFinal",
                column: "IdFormulario");

            migrationBuilder.CreateIndex(
                name: "IX_DeclaracionFormulario_IdFormulario",
                table: "DeclaracionFormulario",
                column: "IdFormulario");

            migrationBuilder.CreateIndex(
                name: "IX_DeclaracionFormulario_IdTipoDeclaracion",
                table: "DeclaracionFormulario",
                column: "IdTipoDeclaracion");

            migrationBuilder.CreateIndex(
                name: "IX_FamiliarPep_IdInfoPep",
                table: "FamiliarPep",
                column: "IdInfoPep");

            migrationBuilder.CreateIndex(
                name: "IX_HistorialEstadoFormulario_IdFormulario",
                table: "HistorialEstadoFormulario",
                column: "IdFormulario");

            migrationBuilder.CreateIndex(
                name: "IX_InformacionFinanciera_IdFormulario",
                table: "InformacionFinanciera",
                column: "IdFormulario",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_InformacionPep_IdFormulario",
                table: "InformacionPep",
                column: "IdFormulario",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_FormularioDatosBasicos_InformacionFinanciera_InformacionFinancieraIdInfoFinanciera",
                table: "FormularioDatosBasicos",
                column: "InformacionFinancieraIdInfoFinanciera",
                principalTable: "InformacionFinanciera",
                principalColumn: "IdInfoFinanciera");

            migrationBuilder.AddForeignKey(
                name: "FK_FormularioDatosBasicos_InformacionPep_InformacionPepIdInfoPep",
                table: "FormularioDatosBasicos",
                column: "InformacionPepIdInfoPep",
                principalTable: "InformacionPep",
                principalColumn: "IdInfoPep");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FormularioDatosBasicos_InformacionFinanciera_InformacionFinancieraIdInfoFinanciera",
                table: "FormularioDatosBasicos");

            migrationBuilder.DropForeignKey(
                name: "FK_FormularioDatosBasicos_InformacionPep_InformacionPepIdInfoPep",
                table: "FormularioDatosBasicos");

            migrationBuilder.DropTable(
                name: "Accionista");

            migrationBuilder.DropTable(
                name: "BeneficiarioFinal");

            migrationBuilder.DropTable(
                name: "DeclaracionFormulario");

            migrationBuilder.DropTable(
                name: "FamiliarPep");

            migrationBuilder.DropTable(
                name: "HistorialEstadoFormulario");

            migrationBuilder.DropTable(
                name: "InformacionFinanciera");

            migrationBuilder.DropTable(
                name: "TipoDeclaracion");

            migrationBuilder.DropTable(
                name: "InformacionPep");

            migrationBuilder.DropIndex(
                name: "IX_FormularioDatosBasicos_InformacionFinancieraIdInfoFinanciera",
                table: "FormularioDatosBasicos");

            migrationBuilder.DropIndex(
                name: "IX_FormularioDatosBasicos_InformacionPepIdInfoPep",
                table: "FormularioDatosBasicos");

            migrationBuilder.DropColumn(
                name: "TipoSociedad",
                table: "PersonaJuridica");

            migrationBuilder.DropColumn(
                name: "InformacionFinancieraIdInfoFinanciera",
                table: "FormularioDatosBasicos");

            migrationBuilder.DropColumn(
                name: "InformacionPepIdInfoPep",
                table: "FormularioDatosBasicos");
        }
    }
}
