using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace WebApplication1.Migrations;

/// <inheritdoc />
public partial class _20261213085714_InicialLostify : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Usuarios",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Nombre = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                Correo = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                PasswordHash = table.Column<string>(type: "text", nullable: false),
                Telefono = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                Rol = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                FechaRegistro = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                Activo = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Usuarios", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Publicaciones",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Titulo = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                Descripcion = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                Tipo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                Categoria = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                Ubicacion = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                FechaSuceso = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                FechaPublicacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                ImagenUrl = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                Estado = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                UsuarioId = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Publicaciones", x => x.Id);
                table.ForeignKey(
                    name: "FK_Publicaciones_Usuarios_UsuarioId",
                    column: x => x.UsuarioId,
                    principalTable: "Usuarios",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Publicaciones_UsuarioId",
            table: "Publicaciones",
            column: "UsuarioId");

        migrationBuilder.CreateIndex(
            name: "IX_Usuarios_Correo",
            table: "Usuarios",
            column: "Correo",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Publicaciones");

        migrationBuilder.DropTable(
            name: "Usuarios");
    }
}
