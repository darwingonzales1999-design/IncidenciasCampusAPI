using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InicialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CategoriasIncidencia",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CategoriasIncidencia", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Incidencias",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Titulo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    CategoriaId = table.Column<int>(type: "int", nullable: false),
                    Edificio = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Aula = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Prioridad = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    ReportadoPor = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FotoRuta = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    VideoRuta = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    FechaReporte = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaResolucion = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Incidencias", x => x.Id);
                    table.CheckConstraint("CK_Incidencias_Descripcion_Min10", "LEN([Descripcion]) >= 10");
                    table.ForeignKey(
                        name: "FK_Incidencias_CategoriasIncidencia_CategoriaId",
                        column: x => x.CategoriaId,
                        principalTable: "CategoriasIncidencia",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "CategoriasIncidencia",
                columns: new[] { "Id", "Nombre" },
                values: new object[,]
                {
                    { 1, "Eléctrica" },
                    { 2, "Aire acondicionado" },
                    { 3, "Red e Internet" },
                    { 4, "Equipo audiovisual" },
                    { 5, "Mobiliario" },
                    { 6, "Limpieza" },
                    { 7, "Seguridad" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_CategoriasIncidencia_Nombre",
                table: "CategoriasIncidencia",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Incidencias_CategoriaId",
                table: "Incidencias",
                column: "CategoriaId");

            migrationBuilder.CreateIndex(
                name: "IX_Incidencias_Estado",
                table: "Incidencias",
                column: "Estado");

            migrationBuilder.CreateIndex(
                name: "IX_Incidencias_FechaReporte",
                table: "Incidencias",
                column: "FechaReporte",
                descending: new bool[0]);

            migrationBuilder.CreateIndex(
                name: "IX_Incidencias_Prioridad",
                table: "Incidencias",
                column: "Prioridad");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Incidencias");

            migrationBuilder.DropTable(
                name: "CategoriasIncidencia");
        }
    }
}
