using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LetraLibre.Migrations
{
    /// <inheritdoc />
    public partial class MigracionInicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Libros",
                columns: table => new
                {
                    id = table.Column<string>(type: "TEXT", nullable: false),
                    titulo = table.Column<string>(type: "TEXT", maxLength: 120, nullable: false),
                    autor = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                    isbn = table.Column<string>(type: "TEXT", nullable: true),
                    editorial = table.Column<string>(type: "TEXT", nullable: true),
                    categoria = table.Column<string>(type: "TEXT", nullable: true),
                    fecha_publicacion = table.Column<DateTime>(type: "TEXT", nullable: false),
                    precio = table.Column<decimal>(type: "TEXT", nullable: false),
                    stock = table.Column<int>(type: "INTEGER", nullable: false),
                    descripcion = table.Column<string>(type: "TEXT", nullable: true),
                    imagen_url = table.Column<string>(type: "TEXT", nullable: true),
                    created_by_id = table.Column<string>(type: "TEXT", nullable: true),
                    created_date = table.Column<DateTime>(type: "TEXT", nullable: false),
                    updated_by_id = table.Column<string>(type: "TEXT", nullable: true),
                    updated_date = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Libros", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "Pedidos",
                columns: table => new
                {
                    id = table.Column<string>(type: "TEXT", nullable: false),
                    nombre_cliente = table.Column<string>(type: "TEXT", maxLength: 120, nullable: false),
                    correo_cliente = table.Column<string>(type: "TEXT", maxLength: 120, nullable: false),
                    estado_pago = table.Column<string>(type: "TEXT", nullable: true),
                    monto_total = table.Column<decimal>(type: "TEXT", nullable: false),
                    referencia_pago = table.Column<string>(type: "TEXT", nullable: true),
                    usuario_id = table.Column<string>(type: "TEXT", nullable: true),
                    departamento_envio = table.Column<string>(type: "TEXT", nullable: true),
                    direccion_envio = table.Column<string>(type: "TEXT", nullable: true),
                    costo_envio = table.Column<decimal>(type: "TEXT", nullable: false),
                    created_by_id = table.Column<string>(type: "TEXT", nullable: true),
                    created_date = table.Column<DateTime>(type: "TEXT", nullable: false),
                    updated_by_id = table.Column<string>(type: "TEXT", nullable: true),
                    updated_date = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pedidos", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "DetallesPedido",
                columns: table => new
                {
                    id = table.Column<string>(type: "TEXT", nullable: false),
                    pedido_id = table.Column<string>(type: "TEXT", nullable: true),
                    libro_id = table.Column<string>(type: "TEXT", nullable: true),
                    cantidad = table.Column<int>(type: "INTEGER", nullable: false),
                    precio_unitario = table.Column<decimal>(type: "TEXT", nullable: false),
                    created_by_id = table.Column<string>(type: "TEXT", nullable: true),
                    created_date = table.Column<DateTime>(type: "TEXT", nullable: false),
                    updated_by_id = table.Column<string>(type: "TEXT", nullable: true),
                    updated_date = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DetallesPedido", x => x.id);
                    table.ForeignKey(
                        name: "FK_DetallesPedido_Libros_libro_id",
                        column: x => x.libro_id,
                        principalTable: "Libros",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_DetallesPedido_Pedidos_pedido_id",
                        column: x => x.pedido_id,
                        principalTable: "Pedidos",
                        principalColumn: "id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_DetallesPedido_libro_id",
                table: "DetallesPedido",
                column: "libro_id");

            migrationBuilder.CreateIndex(
                name: "IX_DetallesPedido_pedido_id",
                table: "DetallesPedido",
                column: "pedido_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DetallesPedido");

            migrationBuilder.DropTable(
                name: "Libros");

            migrationBuilder.DropTable(
                name: "Pedidos");
        }
    }
}
