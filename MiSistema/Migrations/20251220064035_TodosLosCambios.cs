using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MiSistema.Migrations
{
    /// <inheritdoc />
    public partial class TodosLosCambios : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Descripcion",
                table: "Tratamientos",
                newName: "Nombre");

            migrationBuilder.RenameColumn(
                name: "Fecha",
                table: "NotasClinicas",
                newName: "FechaCreacion");

            migrationBuilder.RenameColumn(
                name: "Url",
                table: "FotosNotas",
                newName: "UrlFoto");

            migrationBuilder.AddColumn<bool>(
                name: "Activo",
                table: "Tratamientos",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "DuracionMinutos",
                table: "Tratamientos",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Observaciones",
                table: "NotasClinicas",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaSubida",
                table: "FotosNotas",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "DuracionMinutos",
                table: "CitasDetalles",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "NumeroSesion",
                table: "Citas",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<Guid>(
                name: "SerieTratamientoId",
                table: "Citas",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TotalSesiones",
                table: "Citas",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "BloqueosAgenda",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FechaInicio = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaFin = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Motivo = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BloqueosAgenda", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ConfiguraacionHorarios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DiaSemana = table.Column<int>(type: "int", nullable: false),
                    HoraApertura = table.Column<TimeSpan>(type: "time", nullable: false),
                    HoraCierre = table.Column<TimeSpan>(type: "time", nullable: false),
                    EsDiaLaboral = table.Column<bool>(type: "bit", nullable: false),
                    HoraInicioDescanso = table.Column<TimeSpan>(type: "time", nullable: true),
                    HoraFinDescanso = table.Column<TimeSpan>(type: "time", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConfiguraacionHorarios", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BloqueosAgenda");

            migrationBuilder.DropTable(
                name: "ConfiguraacionHorarios");

            migrationBuilder.DropColumn(
                name: "Activo",
                table: "Tratamientos");

            migrationBuilder.DropColumn(
                name: "DuracionMinutos",
                table: "Tratamientos");

            migrationBuilder.DropColumn(
                name: "Observaciones",
                table: "NotasClinicas");

            migrationBuilder.DropColumn(
                name: "FechaSubida",
                table: "FotosNotas");

            migrationBuilder.DropColumn(
                name: "DuracionMinutos",
                table: "CitasDetalles");

            migrationBuilder.DropColumn(
                name: "NumeroSesion",
                table: "Citas");

            migrationBuilder.DropColumn(
                name: "SerieTratamientoId",
                table: "Citas");

            migrationBuilder.DropColumn(
                name: "TotalSesiones",
                table: "Citas");

            migrationBuilder.RenameColumn(
                name: "Nombre",
                table: "Tratamientos",
                newName: "Descripcion");

            migrationBuilder.RenameColumn(
                name: "FechaCreacion",
                table: "NotasClinicas",
                newName: "Fecha");

            migrationBuilder.RenameColumn(
                name: "UrlFoto",
                table: "FotosNotas",
                newName: "Url");
        }
    }
}
