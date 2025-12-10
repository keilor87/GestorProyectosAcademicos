using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestorProyectosAcademicos.Migrations
{
    /// <inheritdoc />
    public partial class TablaUsuarioProyecto : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Proyectos_Usuarios_CreadorId",
                table: "Proyectos");

            migrationBuilder.DropForeignKey(
                name: "FK_UsuarioProyectos_Proyectos_ProyectoId",
                table: "UsuarioProyectos");

            migrationBuilder.DropForeignKey(
                name: "FK_UsuarioProyectos_Usuarios_UsuarioId",
                table: "UsuarioProyectos");

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaAsignacion",
                table: "UsuarioProyectos",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AlterColumn<string>(
                name: "Titulo",
                table: "Tareas",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Descripcion",
                table: "Tareas",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddForeignKey(
                name: "FK_Proyectos_Usuarios_CreadorId",
                table: "Proyectos",
                column: "CreadorId",
                principalTable: "Usuarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UsuarioProyectos_Proyectos_ProyectoId",
                table: "UsuarioProyectos",
                column: "ProyectoId",
                principalTable: "Proyectos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_UsuarioProyectos_Usuarios_UsuarioId",
                table: "UsuarioProyectos",
                column: "UsuarioId",
                principalTable: "Usuarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Proyectos_Usuarios_CreadorId",
                table: "Proyectos");

            migrationBuilder.DropForeignKey(
                name: "FK_UsuarioProyectos_Proyectos_ProyectoId",
                table: "UsuarioProyectos");

            migrationBuilder.DropForeignKey(
                name: "FK_UsuarioProyectos_Usuarios_UsuarioId",
                table: "UsuarioProyectos");

            migrationBuilder.DropColumn(
                name: "FechaAsignacion",
                table: "UsuarioProyectos");

            migrationBuilder.AlterColumn<string>(
                name: "Titulo",
                table: "Tareas",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Descripcion",
                table: "Tareas",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Proyectos_Usuarios_CreadorId",
                table: "Proyectos",
                column: "CreadorId",
                principalTable: "Usuarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_UsuarioProyectos_Proyectos_ProyectoId",
                table: "UsuarioProyectos",
                column: "ProyectoId",
                principalTable: "Proyectos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UsuarioProyectos_Usuarios_UsuarioId",
                table: "UsuarioProyectos",
                column: "UsuarioId",
                principalTable: "Usuarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
