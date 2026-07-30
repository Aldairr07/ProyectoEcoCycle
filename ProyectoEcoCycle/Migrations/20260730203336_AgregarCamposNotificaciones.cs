using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProyectoEcoCycle.Migrations
{
    /// <inheritdoc />
    public partial class AgregarCamposNotificaciones : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Ubicacion_gps",
                table: "PuntoRecoleccion");

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaRegistro",
                table: "Usuario",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETDATE()");

            migrationBuilder.AddColumn<string>(
                name: "FotoPerfil",
                table: "Usuario",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "Latitud",
                table: "PuntoRecoleccion",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "Longitud",
                table: "PuntoRecoleccion",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<DateTime>(
                name: "Fecha",
                table: "Notificacion",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "Leida",
                table: "Notificacion",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FechaRegistro",
                table: "Usuario");

            migrationBuilder.DropColumn(
                name: "FotoPerfil",
                table: "Usuario");

            migrationBuilder.DropColumn(
                name: "Latitud",
                table: "PuntoRecoleccion");

            migrationBuilder.DropColumn(
                name: "Longitud",
                table: "PuntoRecoleccion");

            migrationBuilder.DropColumn(
                name: "Fecha",
                table: "Notificacion");

            migrationBuilder.DropColumn(
                name: "Leida",
                table: "Notificacion");

            migrationBuilder.AddColumn<string>(
                name: "Ubicacion_gps",
                table: "PuntoRecoleccion",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");
        }
    }
}
