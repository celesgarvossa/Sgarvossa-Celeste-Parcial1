using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Parcial1Programacion3_SgarvossaCeleste.Migrations
{
    /// <inheritdoc />
    public partial class inicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TipoVehiculos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Descripcion = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TipoVehiculos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Vehiculos",
                columns: table => new
                {
                    patente = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    anio = table.Column<int>(type: "int", nullable: false),
                    nombreDuenio = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    tipoVehiculoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vehiculos", x => x.patente);
                    table.ForeignKey(
                        name: "FK_Vehiculos_TipoVehiculos_tipoVehiculoId",
                        column: x => x.tipoVehiculoId,
                        principalTable: "TipoVehiculos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Vehiculos_tipoVehiculoId",
                table: "Vehiculos",
                column: "tipoVehiculoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Vehiculos");

            migrationBuilder.DropTable(
                name: "TipoVehiculos");
        }
    }
}
