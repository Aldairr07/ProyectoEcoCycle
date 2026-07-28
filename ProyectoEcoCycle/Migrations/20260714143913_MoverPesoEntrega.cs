using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProyectoEcoCycle.Migrations
{
    /// <inheritdoc />
    public partial class MoverPesoEntrega : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Peso",
                table: "MaterialReciclable");

            migrationBuilder.AlterColumn<DateTime>(
                name: "Fecha",
                table: "Entrega",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "date");

            migrationBuilder.AlterColumn<string>(
                name: "Estado",
                table: "Entrega",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "Pendiente",
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AddColumn<string>(
                name: "ComentarioRevision",
                table: "Entrega",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaRevision",
                table: "Entrega",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IdAdministradorRevision",
                table: "Entrega",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Observaciones",
                table: "Entrega",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<double>(
                name: "Peso",
                table: "Entrega",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<int>(
                name: "PuntosCalculados",
                table: "Entrega",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ComentarioRevision",
                table: "Entrega");

            migrationBuilder.DropColumn(
                name: "FechaRevision",
                table: "Entrega");

            migrationBuilder.DropColumn(
                name: "IdAdministradorRevision",
                table: "Entrega");

            migrationBuilder.DropColumn(
                name: "Observaciones",
                table: "Entrega");

            migrationBuilder.DropColumn(
                name: "Peso",
                table: "Entrega");

            migrationBuilder.DropColumn(
                name: "PuntosCalculados",
                table: "Entrega");

            migrationBuilder.AddColumn<double>(
                name: "Peso",
                table: "MaterialReciclable",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AlterColumn<DateTime>(
                name: "Fecha",
                table: "Entrega",
                type: "date",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<string>(
                name: "Estado",
                table: "Entrega",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldDefaultValue: "Pendiente");
        }
    }
}
