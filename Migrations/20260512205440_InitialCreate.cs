using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HotelApp.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Clientes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    AlfitrionNombre = table.Column<string>(type: "TEXT", nullable: false),
                    AlfitrionCedula = table.Column<string>(type: "TEXT", nullable: false),
                    AlfitrionNumeroTelefono = table.Column<string>(type: "TEXT", nullable: false),
                    AlfitrionCuentaAPagar = table.Column<decimal>(type: "REAL", nullable: false),
                    AlfitrionAcompanantesNumero = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Clientes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Habitaciones",
                columns: table => new
                {
                    HabitacionId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    HabitacionNumero = table.Column<int>(type: "INTEGER", nullable: false),
                    HabitacionNombre = table.Column<string>(type: "TEXT", nullable: false),
                    HabitacionDisponible = table.Column<bool>(type: "INTEGER", nullable: false),
                    HabitacionPrecioHora = table.Column<decimal>(type: "REAL", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Habitaciones", x => x.HabitacionId);
                });

            migrationBuilder.CreateTable(
                name: "Productos",
                columns: table => new
                {
                    ProductoId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ProductoNombre = table.Column<string>(type: "TEXT", nullable: false),
                    ProductoCodigo = table.Column<string>(type: "TEXT", nullable: false),
                    ProductoPrecio = table.Column<decimal>(type: "REAL", nullable: false),
                    ProductoDescripcion = table.Column<string>(type: "TEXT", nullable: false),
                    ProductoCantidadDisponible = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Productos", x => x.ProductoId);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nombre = table.Column<string>(type: "TEXT", nullable: false),
                    Contrasena = table.Column<string>(type: "TEXT", nullable: false),
                    Cedula = table.Column<string>(type: "TEXT", nullable: false),
                    Telefono = table.Column<string>(type: "TEXT", nullable: false),
                    IsAdmin = table.Column<bool>(type: "INTEGER", nullable: false),
                    LastLogin = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AlfitrionHabitaciones",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    AlfitrionId = table.Column<int>(type: "INTEGER", nullable: false),
                    HabitacionId = table.Column<int>(type: "INTEGER", nullable: false),
                    AlfitrionHabitacionHoraEntrada = table.Column<DateTime>(type: "TEXT", nullable: false),
                    AlfitrionHabitacionHoraSalida = table.Column<DateTime>(type: "TEXT", nullable: true),
                    HabitacionCuentaTotal = table.Column<decimal>(type: "REAL", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AlfitrionHabitaciones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AlfitrionHabitaciones_Clientes_AlfitrionId",
                        column: x => x.AlfitrionId,
                        principalTable: "Clientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AlfitrionHabitaciones_Habitaciones_HabitacionId",
                        column: x => x.HabitacionId,
                        principalTable: "Habitaciones",
                        principalColumn: "HabitacionId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AlfitrionProductos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    AlfitrionId = table.Column<int>(type: "INTEGER", nullable: false),
                    HabitacionId = table.Column<int>(type: "INTEGER", nullable: false),
                    ProductoId = table.Column<int>(type: "INTEGER", nullable: false),
                    CompraCantidad = table.Column<int>(type: "INTEGER", nullable: false),
                    CompraTotal = table.Column<decimal>(type: "REAL", nullable: false),
                    CompraFecha = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AlfitrionProductos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AlfitrionProductos_Clientes_AlfitrionId",
                        column: x => x.AlfitrionId,
                        principalTable: "Clientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AlfitrionProductos_Habitaciones_HabitacionId",
                        column: x => x.HabitacionId,
                        principalTable: "Habitaciones",
                        principalColumn: "HabitacionId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AlfitrionProductos_Productos_ProductoId",
                        column: x => x.ProductoId,
                        principalTable: "Productos",
                        principalColumn: "ProductoId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AlfitrionHabitaciones_AlfitrionId",
                table: "AlfitrionHabitaciones",
                column: "AlfitrionId");

            migrationBuilder.CreateIndex(
                name: "IX_AlfitrionHabitaciones_HabitacionId",
                table: "AlfitrionHabitaciones",
                column: "HabitacionId");

            migrationBuilder.CreateIndex(
                name: "IX_AlfitrionProductos_AlfitrionId",
                table: "AlfitrionProductos",
                column: "AlfitrionId");

            migrationBuilder.CreateIndex(
                name: "IX_AlfitrionProductos_HabitacionId",
                table: "AlfitrionProductos",
                column: "HabitacionId");

            migrationBuilder.CreateIndex(
                name: "IX_AlfitrionProductos_ProductoId",
                table: "AlfitrionProductos",
                column: "ProductoId");

            migrationBuilder.CreateIndex(
                name: "IX_Clientes_AlfitrionCedula",
                table: "Clientes",
                column: "AlfitrionCedula",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Productos_ProductoCodigo",
                table: "Productos",
                column: "ProductoCodigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_Cedula",
                table: "Users",
                column: "Cedula",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AlfitrionHabitaciones");

            migrationBuilder.DropTable(
                name: "AlfitrionProductos");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Clientes");

            migrationBuilder.DropTable(
                name: "Habitaciones");

            migrationBuilder.DropTable(
                name: "Productos");
        }
    }
}
