using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SistemaAlquilerVehiculos.Migrations
{
    /// <inheritdoc />
    public partial class AgregarCatalogoVehiculos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "caracteristicas_principales",
                table: "Vehiculos",
                type: "nvarchar(220)",
                maxLength: 220,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "categoria",
                table: "Vehiculos",
                type: "nvarchar(80)",
                maxLength: 80,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "imagen_url",
                table: "Vehiculos",
                type: "nvarchar(180)",
                maxLength: 180,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "tipo_vehiculo",
                table: "Vehiculos",
                type: "nvarchar(80)",
                maxLength: 80,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "usos_comunes",
                table: "Vehiculos",
                type: "nvarchar(160)",
                maxLength: 160,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "caracteristicas_principales",
                table: "Vehiculos");

            migrationBuilder.DropColumn(
                name: "categoria",
                table: "Vehiculos");

            migrationBuilder.DropColumn(
                name: "imagen_url",
                table: "Vehiculos");

            migrationBuilder.DropColumn(
                name: "tipo_vehiculo",
                table: "Vehiculos");

            migrationBuilder.DropColumn(
                name: "usos_comunes",
                table: "Vehiculos");
        }
    }
}
