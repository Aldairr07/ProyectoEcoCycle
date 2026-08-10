using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProyectoEcoCycle.Migrations
{
    /// <inheritdoc />
    public partial class AgregarPesoYPuntosSolicitudRecogida : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "PesoKg",
                table: "SolicitudRecogida",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<int>(
                name: "PuntosOtorgados",
                table: "SolicitudRecogida",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PesoKg",
                table: "SolicitudRecogida");

            migrationBuilder.DropColumn(
                name: "PuntosOtorgados",
                table: "SolicitudRecogida");
        }
    }
}
