using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MiSistema.Migrations
{
    /// <inheritdoc />
    public partial class agregarNuevo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ClienteId",
                table: "Tratamientos");

            migrationBuilder.DropColumn(
                name: "Motivo",
                table: "Citas");

            migrationBuilder.RenameColumn(
                name: "Obervaciones",
                table: "HistorialesClinicos",
                newName: "Observaciones");

            migrationBuilder.RenameColumn(
                name: "Descripcions",
                table: "FotosNotas",
                newName: "Descripcion");

            migrationBuilder.AddColumn<int>(
                name: "CitaId",
                table: "Pagos",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DispositivoId",
                table: "Pagos",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MpPaymentIntentId",
                table: "Pagos",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TipoIntegracion",
                table: "Pagos",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Fecha",
                table: "NotasClinicas",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AlterColumn<int>(
                name: "Estatus",
                table: "Citas",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<decimal>(
                name: "SaldoPendiente",
                table: "Citas",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "Total",
                table: "Citas",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.CreateTable(
                name: "CitasDetalles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CitaId = table.Column<int>(type: "int", nullable: false),
                    TratamientoId = table.Column<int>(type: "int", nullable: false),
                    Precio = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Observaciones = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CitasDetalles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CitasDetalles_Citas_CitaId",
                        column: x => x.CitaId,
                        principalTable: "Citas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CitasDetalles_Tratamientos_TratamientoId",
                        column: x => x.TratamientoId,
                        principalTable: "Tratamientos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Pagos_CitaId",
                table: "Pagos",
                column: "CitaId");

            migrationBuilder.CreateIndex(
                name: "IX_Pagos_ClienteId",
                table: "Pagos",
                column: "ClienteId");

            migrationBuilder.CreateIndex(
                name: "IX_NotasClinicas_ClienteId",
                table: "NotasClinicas",
                column: "ClienteId");

            migrationBuilder.CreateIndex(
                name: "IX_HistorialesClinicos_ClienteId",
                table: "HistorialesClinicos",
                column: "ClienteId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Citas_ClienteId",
                table: "Citas",
                column: "ClienteId");

            migrationBuilder.CreateIndex(
                name: "IX_CitasDetalles_CitaId",
                table: "CitasDetalles",
                column: "CitaId");

            migrationBuilder.CreateIndex(
                name: "IX_CitasDetalles_TratamientoId",
                table: "CitasDetalles",
                column: "TratamientoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Citas_Clientes_ClienteId",
                table: "Citas",
                column: "ClienteId",
                principalTable: "Clientes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_HistorialesClinicos_Clientes_ClienteId",
                table: "HistorialesClinicos",
                column: "ClienteId",
                principalTable: "Clientes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_NotasClinicas_Clientes_ClienteId",
                table: "NotasClinicas",
                column: "ClienteId",
                principalTable: "Clientes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Pagos_Citas_CitaId",
                table: "Pagos",
                column: "CitaId",
                principalTable: "Citas",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Pagos_Clientes_ClienteId",
                table: "Pagos",
                column: "ClienteId",
                principalTable: "Clientes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Citas_Clientes_ClienteId",
                table: "Citas");

            migrationBuilder.DropForeignKey(
                name: "FK_HistorialesClinicos_Clientes_ClienteId",
                table: "HistorialesClinicos");

            migrationBuilder.DropForeignKey(
                name: "FK_NotasClinicas_Clientes_ClienteId",
                table: "NotasClinicas");

            migrationBuilder.DropForeignKey(
                name: "FK_Pagos_Citas_CitaId",
                table: "Pagos");

            migrationBuilder.DropForeignKey(
                name: "FK_Pagos_Clientes_ClienteId",
                table: "Pagos");

            migrationBuilder.DropTable(
                name: "CitasDetalles");

            migrationBuilder.DropIndex(
                name: "IX_Pagos_CitaId",
                table: "Pagos");

            migrationBuilder.DropIndex(
                name: "IX_Pagos_ClienteId",
                table: "Pagos");

            migrationBuilder.DropIndex(
                name: "IX_NotasClinicas_ClienteId",
                table: "NotasClinicas");

            migrationBuilder.DropIndex(
                name: "IX_HistorialesClinicos_ClienteId",
                table: "HistorialesClinicos");

            migrationBuilder.DropIndex(
                name: "IX_Citas_ClienteId",
                table: "Citas");

            migrationBuilder.DropColumn(
                name: "CitaId",
                table: "Pagos");

            migrationBuilder.DropColumn(
                name: "DispositivoId",
                table: "Pagos");

            migrationBuilder.DropColumn(
                name: "MpPaymentIntentId",
                table: "Pagos");

            migrationBuilder.DropColumn(
                name: "TipoIntegracion",
                table: "Pagos");

            migrationBuilder.DropColumn(
                name: "Fecha",
                table: "NotasClinicas");

            migrationBuilder.DropColumn(
                name: "SaldoPendiente",
                table: "Citas");

            migrationBuilder.DropColumn(
                name: "Total",
                table: "Citas");

            migrationBuilder.RenameColumn(
                name: "Observaciones",
                table: "HistorialesClinicos",
                newName: "Obervaciones");

            migrationBuilder.RenameColumn(
                name: "Descripcion",
                table: "FotosNotas",
                newName: "Descripcions");

            migrationBuilder.AddColumn<int>(
                name: "ClienteId",
                table: "Tratamientos",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<string>(
                name: "Estatus",
                table: "Citas",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "Motivo",
                table: "Citas",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
