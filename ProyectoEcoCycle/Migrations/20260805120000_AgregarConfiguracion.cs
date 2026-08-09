using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProyectoEcoCycle.Migrations
{
    /// <inheritdoc />
    public partial class AgregarConfiguracion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "NotificarAprobadas",
                table: "Usuario",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<bool>(
                name: "NotificarRechazadas",
                table: "Usuario",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<bool>(
                name: "NotificarRecompensas",
                table: "Usuario",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<bool>(
                name: "NotificarSistema",
                table: "Usuario",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<int>(
                name: "IdPuntoFavorito",
                table: "Usuario",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "TarifaMaterial",
                columns: table => new
                {
                    IdTarifa = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Tipo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PuntosPorKg = table.Column<int>(type: "int", nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_tarifa_material", x => x.IdTarifa);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TarifaMaterial_Tipo",
                table: "TarifaMaterial",
                column: "Tipo",
                unique: true);

            // Siembra las tarifas que ya estaban fijas en el código
            // (Donar.Razor / AdminDonaciones.razor) para no cambiar el
            // comportamiento actual al desplegar esta migración.
            migrationBuilder.InsertData(
                table: "TarifaMaterial",
                columns: new[] { "Tipo", "PuntosPorKg", "Activo" },
                values: new object[,]
                {
                    { "Plástico", 10, true },
                    { "Aluminio", 20, true },
                    { "Papel", 5, true },
                    { "Cartón", 6, true },
                    { "Vidrio", 8, true },
                    { "Electrónico", 30, true },
                    { "Otro", 3, true }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TarifaMaterial");

            migrationBuilder.DropColumn(
                name: "NotificarAprobadas",
                table: "Usuario");

            migrationBuilder.DropColumn(
                name: "NotificarRechazadas",
                table: "Usuario");

            migrationBuilder.DropColumn(
                name: "NotificarRecompensas",
                table: "Usuario");

            migrationBuilder.DropColumn(
                name: "NotificarSistema",
                table: "Usuario");

            migrationBuilder.DropColumn(
                name: "IdPuntoFavorito",
                table: "Usuario");
        }
    }
}
