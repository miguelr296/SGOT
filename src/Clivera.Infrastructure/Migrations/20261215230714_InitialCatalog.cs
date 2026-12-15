using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Clivera.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCatalog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BusinessParameters",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Key = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Value = table.Column<decimal>(type: "decimal(7,2)", nullable: true),
                    Unit = table.Column<string>(type: "nvarchar(12)", maxLength: 12, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BusinessParameters", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GarmentTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GarmentTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "BusinessParameters",
                columns: new[] { "Id", "Description", "Key", "Unit", "Value" },
                values: new object[,]
                {
                    { 1, "Puntadas por minuto de la bordadora (R05)", "StitchesPerMinute", "puntadas/min", null },
                    { 2, "Buffer de imprevistos sobre el tiempo calculado (R06)", "UnexpectedDelayBuffer", "%", null },
                    { 3, "Minutos en 'En Máquina' antes de la alerta visual (R09)", "MachineAlertThreshold", "min", 120m },
                    { 4, "Minutos de inactividad para cerrar la sesión (R18)", "SessionInactivity", "min", null },
                    { 5, "Tarifa base por millar de puntadas (R17)", "RatePerThousandStitches", "S/", null },
                    { 6, "Meta mensual de ingresos: alquiler y cuota del préstamo (R26)", "MonthlyIncomeTarget", "S/", null },
                    { 7, "Umbral del aviso suave de contraste de tiempo (R27, D22)", "TimeContrastThreshold", "%", 25m }
                });

            migrationBuilder.InsertData(
                table: "GarmentTypes",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[,]
                {
                    { 1, null, "Polo" },
                    { 2, null, "Camiseta" },
                    { 3, null, "Casaca" },
                    { 4, null, "Short" },
                    { 5, null, "Estola" }
                });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Administrador" },
                    { 2, "Operador" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_BusinessParameters_Key",
                table: "BusinessParameters",
                column: "Key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_GarmentTypes_Name",
                table: "GarmentTypes",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Roles_Name",
                table: "Roles",
                column: "Name",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BusinessParameters");

            migrationBuilder.DropTable(
                name: "GarmentTypes");

            migrationBuilder.DropTable(
                name: "Roles");
        }
    }
}
